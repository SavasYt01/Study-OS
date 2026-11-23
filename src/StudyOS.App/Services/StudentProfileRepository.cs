using System.Globalization;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

public sealed class StudentProfileRepository(DatabaseContext databaseContext) : IStudentProfileRepository
{
    public const string DeferredSettingKey = "onboarding_deferred";

    public async Task<StudentProfile?> LoadAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await databaseContext.CreateConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM student_profile WHERE id = 1;";
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new StudentProfile
        {
            DisplayName = GetString(reader, "display_name"),
            GradeLevel = reader.GetInt32(reader.GetOrdinal("grade_level")),
            TargetProgram = GetString(reader, "target_program"),
            ScopeSchool = reader.GetInt32(reader.GetOrdinal("scope_school")) == 1,
            ScopeTyt = reader.GetInt32(reader.GetOrdinal("scope_tyt")) == 1,
            ScopeAyt = reader.GetInt32(reader.GetOrdinal("scope_ayt")) == 1,
            ScopeEnglish = reader.GetInt32(reader.GetOrdinal("scope_english")) == 1,
            ScopeCoding = reader.GetInt32(reader.GetOrdinal("scope_coding")) == 1,
            ScoreType = GetNullableString(reader, "score_type"),
            EnglishLevel = GetNullableString(reader, "english_level") ?? "A1",
            CodingGoal = GetNullableString(reader, "coding_goal") ?? "csharp",
            DailyTargetMinutes = reader.GetInt32(reader.GetOrdinal("daily_target_minutes")),
            SetupCompletedAt = ParseTimestamp(GetNullableString(reader, "created_at"))
        };
    }

    public async Task<bool> HasProfileAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await databaseContext.CreateConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT EXISTS(SELECT 1 FROM student_profile WHERE id = 1);";
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) == 1;
    }

    public async Task<bool> IsDeferredAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await databaseContext.CreateConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT value FROM app_settings WHERE key = $key;";
        command.Parameters.AddWithValue("$key", DeferredSettingKey);
        var value = (await command.ExecuteScalarAsync(cancellationToken))?.ToString();
        return string.Equals(value, "1", StringComparison.Ordinal);
    }

    public async Task SetDeferredAsync(bool deferred, CancellationToken cancellationToken = default)
    {
        await using var connection = await databaseContext.CreateConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO app_settings (key, value, updated_at) VALUES ($key, $value, CURRENT_TIMESTAMP)
            ON CONFLICT(key) DO UPDATE SET value = excluded.value, updated_at = CURRENT_TIMESTAMP;
            """;
        command.Parameters.AddWithValue("$key", DeferredSettingKey);
        command.Parameters.AddWithValue("$value", deferred ? "1" : "0");
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<SchoolSlot>, IReadOnlyList<StudyAvailabilitySlot>)> LoadSlotsAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = await databaseContext.CreateConnectionAsync(cancellationToken);
        var schoolSlots = new List<SchoolSlot>();
        var availabilitySlots = new List<StudyAvailabilitySlot>();

        await using (var schoolCommand = connection.CreateCommand())
        {
            schoolCommand.CommandText = """
                SELECT day_of_week, start_time, end_time, subject_name
                FROM school_schedule WHERE profile_id = 1 ORDER BY day_of_week, start_time, id;
                """;
            await using var reader = await schoolCommand.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                schoolSlots.Add(new SchoolSlot
                {
                    DayOfWeek = reader.GetInt32(0),
                    StartTime = ParseTime(reader.GetString(1)),
                    EndTime = ParseTime(reader.GetString(2)),
                    SubjectName = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
                });
            }
        }

        await using (var availabilityCommand = connection.CreateCommand())
        {
            availabilityCommand.CommandText = """
                SELECT day_of_week, start_time, end_time
                FROM study_availability WHERE profile_id = 1 ORDER BY day_of_week, start_time, id;
                """;
            await using var reader = await availabilityCommand.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                availabilitySlots.Add(new StudyAvailabilitySlot
                {
                    DayOfWeek = reader.GetInt32(0),
                    StartTime = ParseTime(reader.GetString(1)),
                    EndTime = ParseTime(reader.GetString(2))
                });
            }
        }

        return (schoolSlots, availabilitySlots);
    }

    public async Task SaveAsync(
        StudentProfile profile,
        IReadOnlyList<SchoolSlot> schoolSlots,
        IReadOnlyList<StudyAvailabilitySlot> availabilitySlots,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await databaseContext.CreateConnectionAsync(cancellationToken);
        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            await using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = """
                    INSERT INTO student_profile (
                        id, display_name, grade_level, target_program,
                        scope_school, scope_tyt, scope_ayt, scope_english, scope_coding,
                        score_type, english_level, coding_goal, daily_target_minutes, updated_at)
                    VALUES (
                        1, $name, $grade, $target,
                        $school, $tyt, $ayt, $english, $coding,
                        $score, $englishLevel, $codingGoal, $minutes, CURRENT_TIMESTAMP)
                    ON CONFLICT(id) DO UPDATE SET
                        display_name = excluded.display_name,
                        grade_level = excluded.grade_level,
                        target_program = excluded.target_program,
                        scope_school = excluded.scope_school,
                        scope_tyt = excluded.scope_tyt,
                        scope_ayt = excluded.scope_ayt,
                        scope_english = excluded.scope_english,
                        scope_coding = excluded.scope_coding,
                        score_type = excluded.score_type,
                        english_level = excluded.english_level,
                        coding_goal = excluded.coding_goal,
                        daily_target_minutes = excluded.daily_target_minutes,
                        updated_at = CURRENT_TIMESTAMP;
                    """;
                AddProfileParameters(command, profile);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await ExecuteAsync(connection, transaction,
                "DELETE FROM school_schedule WHERE profile_id = 1;", cancellationToken);
            await ExecuteAsync(connection, transaction,
                "DELETE FROM study_availability WHERE profile_id = 1;", cancellationToken);

            for (var i = 0; i < schoolSlots.Count; i++)
            {
                var slot = schoolSlots[i];
                await using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = """
                    INSERT INTO school_schedule
                        (profile_id, day_of_week, start_time, end_time, subject_name, sort_order)
                    VALUES (1, $day, $start, $end, $subject, $order);
                    """;
                command.Parameters.AddWithValue("$day", slot.DayOfWeek);
                command.Parameters.AddWithValue("$start", FormatTime(slot.StartTime));
                command.Parameters.AddWithValue("$end", FormatTime(slot.EndTime));
                command.Parameters.AddWithValue("$subject", slot.SubjectName.Trim());
                command.Parameters.AddWithValue("$order", i);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            for (var i = 0; i < availabilitySlots.Count; i++)
            {
                var slot = availabilitySlots[i];
                await using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = """
                    INSERT INTO study_availability
                        (profile_id, day_of_week, start_time, end_time, sort_order)
                    VALUES (1, $day, $start, $end, $order);
                    """;
                command.Parameters.AddWithValue("$day", slot.DayOfWeek);
                command.Parameters.AddWithValue("$start", FormatTime(slot.StartTime));
                command.Parameters.AddWithValue("$end", FormatTime(slot.EndTime));
                command.Parameters.AddWithValue("$order", i);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<int> SeedSubjectsAsync(
        StudentProfile profile,
        IReadOnlyList<SchoolSlot> schoolSlots,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await databaseContext.CreateConnectionAsync(cancellationToken);
        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken);
        var inserted = 0;
        try
        {
            var order = 0;
            foreach (var (name, category) in SubjectCatalog.Build(profile, schoolSlots))
            {
                await using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = """
                    INSERT INTO subjects (name, category, sort_order, is_active)
                    SELECT $name, $category, $order, 1
                    WHERE NOT EXISTS (
                        SELECT 1 FROM subjects WHERE name = $name AND category = $category
                    );
                    """;
                command.Parameters.AddWithValue("$name", name);
                command.Parameters.AddWithValue("$category", category);
                command.Parameters.AddWithValue("$order", order++);
                inserted += await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return inserted;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static void AddProfileParameters(SqliteCommand command, StudentProfile profile)
    {
        command.Parameters.AddWithValue("$name", profile.DisplayName.Trim());
        command.Parameters.AddWithValue("$grade", profile.GradeLevel);
        command.Parameters.AddWithValue("$target", profile.TargetProgram.Trim());
        command.Parameters.AddWithValue("$school", profile.ScopeSchool ? 1 : 0);
        command.Parameters.AddWithValue("$tyt", profile.ScopeTyt ? 1 : 0);
        command.Parameters.AddWithValue("$ayt", profile.ScopeAyt ? 1 : 0);
        command.Parameters.AddWithValue("$english", profile.ScopeEnglish ? 1 : 0);
        command.Parameters.AddWithValue("$coding", profile.ScopeCoding ? 1 : 0);
        command.Parameters.AddWithValue("$score", (object?)profile.ScoreType ?? DBNull.Value);
        command.Parameters.AddWithValue("$englishLevel", profile.EnglishLevel);
        command.Parameters.AddWithValue("$codingGoal", profile.CodingGoal);
        command.Parameters.AddWithValue("$minutes", profile.DailyTargetMinutes);
    }

    private static async Task ExecuteAsync(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string sql,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static string GetString(SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
    }

    private static string? GetNullableString(SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    private static DateTime? ParseTimestamp(string? value) =>
        DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : null;

    private static string FormatTime(TimeSpan value) => value.ToString(@"hh\:mm", CultureInfo.InvariantCulture);

    private static TimeSpan ParseTime(string value) =>
        TimeSpan.TryParseExact(value, @"hh\:mm", CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : TimeSpan.Zero;
}
