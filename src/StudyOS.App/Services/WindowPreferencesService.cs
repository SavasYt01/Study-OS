using System.Text.Json;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

public sealed record WindowPreferences(double Width, double Height, bool Maximized)
{
    public static WindowPreferences Default => new(1480, 900, false);
}

public sealed class WindowPreferencesService(DatabaseContext databaseContext)
{
    private const string SettingKey = "window_preferences";

    public async Task<WindowPreferences> LoadAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await databaseContext.CreateConnectionAsync(cancellationToken);
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT value FROM app_settings WHERE key = $key;";
            command.Parameters.AddWithValue("$key", SettingKey);
            var json = (await command.ExecuteScalarAsync(cancellationToken))?.ToString();
            if (string.IsNullOrWhiteSpace(json)) return WindowPreferences.Default;

            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            var width = root.TryGetProperty("width", out var w) && w.TryGetDouble(out var parsedWidth) ? parsedWidth : 1480;
            var height = root.TryGetProperty("height", out var h) && h.TryGetDouble(out var parsedHeight) ? parsedHeight : 900;
            var maximized = root.TryGetProperty("maximized", out var m) &&
                            m.ValueKind == JsonValueKind.True;
            return new WindowPreferences(
                Math.Clamp(width, 1000, 3840),
                Math.Clamp(height, 600, 2160),
                maximized);
        }
        catch
        {
            return WindowPreferences.Default;
        }
    }

    public async Task SaveAsync(WindowPreferences preferences, CancellationToken cancellationToken = default)
    {
        await using var connection = await databaseContext.CreateConnectionAsync(cancellationToken);
        await using var command = CreateSaveCommand(connection, preferences);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Pencere kapanırken senkron kayıt: async fire-and-forget çağrısı process çıkışında kaybolabilir.
    /// </summary>
    public void Save(WindowPreferences preferences)
    {
        using var connection = databaseContext.CreateConnection();
        using var command = CreateSaveCommand(connection, preferences);
        command.ExecuteNonQuery();
    }

    private static SqliteCommand CreateSaveCommand(SqliteConnection connection, WindowPreferences preferences)
    {
        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO app_settings (key, value, updated_at) VALUES ($key, $value, CURRENT_TIMESTAMP)
            ON CONFLICT(key) DO UPDATE SET value = excluded.value, updated_at = CURRENT_TIMESTAMP;
            """;
        command.Parameters.AddWithValue("$key", SettingKey);
        // Kayıt ve yükleme aynı sınırları kullanır; simge durumuna küçültülmüş
        // pencere veya çoklu monitör boyutu bozuk tercih olarak kalıcılaşmaz.
        command.Parameters.AddWithValue("$value", JsonSerializer.Serialize(new
        {
            width = Math.Clamp(preferences.Width, 1000, 3840),
            height = Math.Clamp(preferences.Height, 600, 2160),
            maximized = preferences.Maximized
        }));
        return command;
    }
}
