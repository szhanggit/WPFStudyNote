using System.Windows;
using System.Windows.Threading;

namespace Ex05_Dispatcher;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _clock;
    private CancellationTokenSource? _cts;

    public MainWindow()
    {
        InitializeComponent();

        // DispatcherTimer raises Tick ON THE UI THREAD, so it may touch controls directly.
        _clock = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _clock.Tick += (_, _) => txtClock.Text = DateTime.Now.ToString("HH:mm:ss.f");
        _clock.Start();
    }

    // ---------- 1. blocking the UI thread ----------
    private void BlockUi_Click(object sender, RoutedEventArgs e)
    {
        Log("UI thread busy for 3 s: the window does not repaint or respond...");
        for (int i = 1; i <= 30; i++)
        {
            pbar1.Value = i * 100 / 30;   // set, but never painted until the loop ends
            Thread.Sleep(100);
        }
        Log("...done. Only the final value was ever shown.");
    }

    // ---------- 2. wrong thread ----------
    private async void WrongThread_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await Task.Run(() => pbar1.Value = 50);
        }
        catch (InvalidOperationException ex)
        {
            Log("InvalidOperationException: " + ex.Message);
        }
    }

    // ---------- 3. the tutorial's Dispatcher.Invoke ----------
    private void Invoke_Click(object sender, RoutedEventArgs e)
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;
        btnInvoke.IsEnabled = false;

        Task.Run(() =>
        {
            for (int i = 1; i <= 100 && !token.IsCancellationRequested; i++)
            {
                // Hand the UI update to the thread that owns pbar1.
                pbar1.Dispatcher.Invoke(() =>
                {
                    pbar1.Value = i;
                    txtProgress.Text = $"Dispatcher.Invoke: {i}%  (worker thread {Environment.CurrentManagedThreadId} waits for each update)";
                });
                Thread.Sleep(30);
            }
            Dispatcher.Invoke(() => btnInvoke.IsEnabled = true);
        });
    }

    // ---------- 4. async/await + IProgress ----------
    private async void Async_Click(object sender, RoutedEventArgs e)
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        btnAsync.IsEnabled = false;

        // Progress<T> captures the UI thread's SynchronizationContext when it is created:
        // its callback always runs on the UI thread. No Dispatcher call needed.
        var progress = new Progress<int>(p =>
        {
            pbar1.Value = p;
            txtProgress.Text = $"IProgress<int>: {p}%";
        });

        try
        {
            int result = await Task.Run(() => DoWork(progress, _cts.Token));
            Log($"async work finished, result = {result}");   // back on the UI thread after await
        }
        catch (OperationCanceledException)
        {
            Log("async work cancelled");
        }
        finally
        {
            btnAsync.IsEnabled = true;
        }
    }

    /// <summary>"Business" code: knows nothing about WPF, only reports progress.</summary>
    private static int DoWork(IProgress<int> progress, CancellationToken token)
    {
        int sum = 0;
        for (int i = 1; i <= 100; i++)
        {
            token.ThrowIfCancellationRequested();
            Thread.Sleep(30);
            sum += i;
            progress.Report(i);
        }
        return sum;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => _cts?.Cancel();

    // ---------- 5. Invoke vs BeginInvoke ----------
    private void Order_Click(object sender, RoutedEventArgs e)
    {
        Log("---");
        Task.Run(() =>
        {
            Log("worker: before Invoke");
            Dispatcher.Invoke(() => Log("UI: inside Invoke (worker is waiting)"));
            Log("worker: after Invoke (the UI work is already done)");

            Log("worker: before BeginInvoke");
            Dispatcher.BeginInvoke(() => Log("UI: inside BeginInvoke (ran later)"));
            Log("worker: after BeginInvoke (returned at once)");

            var op = Dispatcher.InvokeAsync(() => 6 * 7);
            Log($"worker: InvokeAsync returned a {op.GetType().Name}; awaiting it gives {op.Task.Result}");
        });
    }

    private void ThreadInfo_Click(object sender, RoutedEventArgs e)
    {
        Log($"UI thread id = {Environment.CurrentManagedThreadId}, Dispatcher.Thread id = {Dispatcher.Thread.ManagedThreadId}, CheckAccess() = {Dispatcher.CheckAccess()}");
        Task.Run(() => Log($"worker thread id = {Environment.CurrentManagedThreadId}, CheckAccess() = {Dispatcher.CheckAccess()}"));
    }

    private void ClearLog_Click(object sender, RoutedEventArgs e) => lstLog.Items.Clear();

    /// <summary>Thread-safe logging: marshals to the UI thread when called from a worker.</summary>
    private void Log(string text)
    {
        string line = $"{DateTime.Now:HH:mm:ss.fff} [T{Environment.CurrentManagedThreadId,2}] {text}";
        if (Dispatcher.CheckAccess()) AddLine(line);
        else Dispatcher.BeginInvoke(() => AddLine(line));
    }

    private void AddLine(string line)
    {
        lstLog.Items.Add(line);
        lstLog.ScrollIntoView(line);
    }

    protected override void OnClosed(EventArgs e)
    {
        _cts?.Cancel();
        _clock.Stop();
        base.OnClosed(e);
    }
}
