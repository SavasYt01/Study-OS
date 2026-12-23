using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using StudyOS.App;

namespace StudyOS.Tests;

/// <summary>
/// WPF testleri için process-wide Application nesnesini tek STA thread'de
/// oluşturan küçük runtime. Testler bu runtime üzerinden seri çalışır.
/// </summary>
internal static class WpfTestRuntime
{
    private static readonly Lazy<Runner> Current = new(() => new Runner(), LazyThreadSafetyMode.ExecutionAndPublication);

    public static void Run(Action action) => Current.Value.Run(action);

    private sealed class Runner
    {
        private readonly BlockingCollection<WorkItem> _actions = new();
        private readonly ManualResetEventSlim _ready = new();
        private Exception? _initializationError;

        public Runner()
        {
            var thread = new Thread(() =>
            {
                try
                {
                    var app = new StudyOS.App.App();
                    app.InitializeComponent();
                    app.ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown;
                }
                catch (Exception exception)
                {
                    _initializationError = exception;
                }
                finally
                {
                    _ready.Set();
                }

                if (_initializationError is not null) return;
                foreach (var work in _actions.GetConsumingEnumerable())
                {
                    try
                    {
                        work.Action();
                        work.Completion.TrySetResult(true);
                    }
                    catch (Exception exception)
                    {
                        work.Completion.TrySetException(exception);
                    }
                }
            })
            {
                IsBackground = true,
                Name = "StudyOS WPF tests"
            };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            _ready.Wait();
            if (_initializationError is not null)
                throw new InvalidOperationException("WPF test application başlatılamadı.", _initializationError);
        }

        public void Run(Action action)
        {
            var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            _actions.Add(new WorkItem(action, completion));
            completion.Task.GetAwaiter().GetResult();
        }
    }

    private sealed record WorkItem(Action Action, TaskCompletionSource<bool> Completion);
}
