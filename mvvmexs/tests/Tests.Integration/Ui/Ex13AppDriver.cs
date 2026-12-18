using System.Diagnostics;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.UIA3;

namespace Tests.Integration.Ui;

/// <summary>
/// Starts Ex13.App.exe with its own temporary database and offers small helpers to drive it.
/// Controls are found by AutomationProperties.AutomationId (set in the XAML), not by position or text,
/// so the tests survive layout changes.
/// </summary>
public sealed class Ex13AppDriver : IDisposable
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);

    private readonly TempDatabase _database = new();
    private readonly UIA3Automation _automation = new();
    private readonly Application _app;

    public Ex13AppDriver()
    {
        var startInfo = new ProcessStartInfo(LocateExe());
        startInfo.ArgumentList.Add("--db");
        startInfo.ArgumentList.Add(_database.Path);
        _app = Application.Launch(startInfo);
    }

    // ---------------- windows ----------------

    /// <summary>Waits for a top-level or modal window with the given title.</summary>
    public Window WaitForWindow(string title)
    {
        var window = Retry.WhileNull(() => FindWindow(title), Timeout, TimeSpan.FromMilliseconds(200)).Result;
        return window ?? throw new TimeoutException($"Window '{title}' did not appear.");
    }

    private Window? FindWindow(string title)
    {
        foreach (var window in _app.GetAllTopLevelWindows(_automation))
        {
            if (window.Title == title) return window;
            foreach (var modal in window.ModalWindows)
            {
                if (modal.Title == title) return modal;
            }
        }
        return null;
    }

    // ---------------- elements ----------------

    public static AutomationElement Find(AutomationElement parent, string automationId)
    {
        var element = Retry.WhileNull(() => parent.FindFirstDescendant(cf => cf.ByAutomationId(automationId)),
            Timeout, TimeSpan.FromMilliseconds(100)).Result;
        return element ?? throw new InvalidOperationException($"Element '{automationId}' not found.");
    }

    public static void SetText(AutomationElement parent, string automationId, string text)
    {
        // ValuePattern.SetValue: like typing, it fires TextChanged, so the binding updates the ViewModel.
        Find(parent, automationId).AsTextBox().Text = text;
        Wait.UntilInputIsProcessed();
    }

    public static void Click(AutomationElement parent, string automationId)
    {
        var button = Find(parent, automationId).AsButton();
        // A command-bound button is disabled until CanExecute is true; wait for that.
        Retry.WhileFalse(() => button.IsEnabled, Timeout);
        button.Invoke();
        Wait.UntilInputIsProcessed();
    }

    /// <summary>For a TextBlock, the UIA Name is its text. Waits until it matches.</summary>
    public static string WaitForText(AutomationElement parent, string automationId, Func<string, bool> condition)
    {
        var element = Find(parent, automationId);
        Retry.WhileFalse(() => condition(element.Name), Timeout, TimeSpan.FromMilliseconds(100));
        return element.Name;
    }

    // ---------------- flows ----------------

    /// <summary>Fills in the login window and clicks "Log in".</summary>
    public Window SubmitLogin(string userName, string password)
    {
        var login = WaitForWindow("Ex13 - Login");
        SetText(login, "UserNameBox", userName);

        // PasswordBox does not support ValuePattern.SetValue, so type the password with the keyboard.
        Find(login, "PasswordBox").Focus();
        Keyboard.Type(password);
        Wait.UntilInputIsProcessed();

        Click(login, "LoginButton");
        return login;
    }

    public Window LoginAsAdmin()
    {
        SubmitLogin("admin", "123456");
        return WaitForWindow("Ex13 - Student Management");
    }

    // ---------------- cleanup ----------------

    public void Dispose()
    {
        try
        {
            if (!_app.HasExited)
            {
                _app.Kill();
                using var process = Process.GetProcessById(_app.ProcessId);
                process.WaitForExit(5000);
            }
        }
        catch (ArgumentException)
        {
            // already exited
        }
        _app.Dispose();
        _automation.Dispose();
        _database.Dispose();
    }

    /// <summary>
    /// Finds Ex13.App.exe in the source tree, built with the same configuration as this test assembly.
    /// </summary>
    private static string LocateExe()
    {
        var baseDir = AppContext.BaseDirectory;
        var configuration = baseDir.Contains($"{Path.DirectorySeparatorChar}Release{Path.DirectorySeparatorChar}") ? "Release" : "Debug";

        var dir = new DirectoryInfo(baseDir);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "MvvmExamples.sln")))
        {
            dir = dir.Parent;
        }
        if (dir is null) throw new DirectoryNotFoundException("Could not find MvvmExamples.sln above " + baseDir);

        var exe = Path.Combine(dir.FullName, "src", "Ex13_ThreeLayer", "Ex13.App", "bin", configuration, "net8.0-windows", "Ex13.App.exe");
        if (!File.Exists(exe)) throw new FileNotFoundException("Build Ex13.App first.", exe);
        return exe;
    }
}
