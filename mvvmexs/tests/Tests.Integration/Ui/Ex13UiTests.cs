using FlaUI.Core.AutomationElements;
using Xunit;
using static Tests.Integration.Ui.Ex13AppDriver;

namespace Tests.Integration.Ui;

/// <summary>
/// End-to-end tests: the real app, the real ViewModels, the real BLL/DAL and a real SQLite file.
/// They need an interactive desktop session (they move the keyboard focus).
/// Run only these:      dotnet test --filter Category=UI
/// Run everything else: dotnet test --filter Category!=UI
///
/// All UI tests are in one class, so xUnit runs them one after another (never two apps at once).
/// </summary>
[Trait("Category", "UI")]
public sealed class Ex13UiTests : IDisposable
{
    private readonly Ex13AppDriver _driver = new();

    public void Dispose() => _driver.Dispose();

    [Fact]
    public void Login_with_valid_credentials_opens_the_main_window()
    {
        var main = _driver.LoginAsAdmin();

        var welcome = WaitForText(main, "WelcomeText", t => t.Length > 0);
        Assert.Equal("Welcome, Administrator (Admin)", welcome);
        Assert.Equal("Total: 35", WaitForText(main, "StatusText", t => t.StartsWith("Total")));
    }

    [Fact]
    public void Login_with_a_wrong_password_shows_an_error_and_stays()
    {
        var login = _driver.SubmitLogin("admin", "wrong");

        var error = WaitForText(login, "ErrorText", t => t.Length > 0);
        Assert.Equal("User name or password is incorrect.", error);
    }

    [Fact]
    public void Pager_moves_to_the_next_page()
    {
        var main = _driver.LoginAsAdmin();
        Assert.Equal("Page 1 / 4", WaitForText(main, "PageInfoText", t => t.StartsWith("Page")));

        Click(main, "NextPageButton");

        Assert.Equal("Page 2 / 4", WaitForText(main, "PageInfoText", t => t == "Page 2 / 4"));
    }

    [Fact]
    public void A_new_student_is_saved_and_can_be_found()
    {
        var main = _driver.LoginAsAdmin();

        // Open the modal editor and fill it in.
        Click(main, "AddButton");
        var editor = _driver.WaitForWindow("Add student");
        SetText(editor, "StudentNoBox", "S2099001");
        SetText(editor, "StudentNameBox", "Zed Tester");
        SetText(editor, "AgeBox", "21");
        Click(editor, "SaveButton");

        // Search for the new student.
        SetText(main, "KeywordBox", "Zed Tester");
        Click(main, "SearchButton");

        Assert.Equal("Total: 1", WaitForText(main, "StatusText", t => t == "Total: 1"));
        var grid = Find(main, "StudentGrid");
        Assert.NotNull(grid.FindFirstDescendant(cf => cf.ByName("Zed Tester")));
    }

    [Fact]
    public void An_invalid_student_keeps_the_editor_open_with_the_BLL_message()
    {
        var main = _driver.LoginAsAdmin();

        Click(main, "AddButton");
        var editor = _driver.WaitForWindow("Add student");
        SetText(editor, "StudentNoBox", "S2025001"); // already exists in the seed data
        SetText(editor, "StudentNameBox", "Duplicate");
        Click(editor, "SaveButton");

        var error = WaitForText(editor, "EditErrorText", t => t.Length > 0);
        Assert.Equal("Student number S2025001 already exists.", error);
    }
}
