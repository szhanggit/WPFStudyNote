using System.IO;
using System.Windows;
using Ex13.App.Infrastructure;
using Ex13.App.Services;
using Ex13.App.Views;
using Ex13.BLL;

namespace Ex13.App;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // The database path can be passed on the command line ("--db <path>").
        // The UI tests use that to run against a fresh, temporary database.
        var databasePath = GetArgument(e.Args, "--db")
            ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                            "MvvmExamples", "ex13.db");

        // Composition root: create the BLL services once and hand them to the navigator.
        var bll = new BllContext(databasePath);
        var navigator = new AppNavigator(bll.UserBll, bll.StudentBll, new MessageBoxService());

        // Register every window under its key (WindowManager from Ex07).
        WindowManager.Register<LoginWindow>(AppNavigator.LoginWindowKey);
        WindowManager.Register<MainWindow>(AppNavigator.MainWindowKey);
        WindowManager.Register<StudentEditWindow>(AppNavigator.StudentEditWindowKey);

        navigator.ShowLoginWindow();
    }

    private static string? GetArgument(string[] args, string name)
    {
        var index = Array.IndexOf(args, name);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }
}
