using Ex13.App.Services;
using Ex13.App.ViewModels;
using Ex13.BLL;
using Ex13.Common;
using Ex13.Models;
using Xunit;

namespace Tests.Unit;

/// <summary>
/// Ex13's ViewModels tested against in-memory fakes of the BLL and the navigator:
/// no database, no windows. (The real BLL + SQLite is covered by Tests.Integration.)
/// </summary>
public class Ex13_ViewModelTests
{
    // ---------------- fakes ----------------

    private sealed class FakeUserBll : IUserBll
    {
        public OperationResult<UserInfo> Login(string userName, string password)
            => userName == "admin" && password == "123456"
                ? OperationResult<UserInfo>.Ok(new UserInfo { UserName = "admin", RealName = "Admin", Role = UserRole.Admin })
                : OperationResult<UserInfo>.Fail("User name or password is incorrect.");
    }

    private sealed class FakeStudentBll : IStudentBll
    {
        public List<Student> Students { get; } = Enumerable.Range(1, 23)
            .Select(i => new Student { StudentId = i, StudentNo = $"S2025{i:000}", StudentName = $"Student {i}", Age = 20, ClassId = 1 })
            .ToList();

        public OperationResult<int> NextSaveResult { get; set; } = OperationResult<int>.Ok(99);
        public Student? LastSaved { get; private set; }
        public List<int> Deleted { get; } = new();

        public PagedResult<Student> Query(StudentQuery q)
        {
            var filtered = Students.Where(s => string.IsNullOrEmpty(q.Keyword) || s.StudentName.Contains(q.Keyword)).ToList();
            var page = filtered.Skip((q.PageIndex - 1) * q.PageSize).Take(q.PageSize).ToList();
            return new PagedResult<Student>(page, filtered.Count, q.PageIndex, q.PageSize);
        }

        public Student? GetById(int id) => Students.FirstOrDefault(s => s.StudentId == id);
        public IReadOnlyList<ClassInfo> GetClasses() => new[] { new ClassInfo { ClassId = 1, ClassName = "Class 1" } };

        public OperationResult<int> Save(Student s)
        {
            LastSaved = s;
            return NextSaveResult;
        }

        public OperationResult Delete(int id)
        {
            Deleted.Add(id);
            Students.RemoveAll(s => s.StudentId == id);
            return OperationResult.Ok();
        }
    }

    private sealed class FakeNavigator : IAppNavigator
    {
        public UserInfo? MainWindowUser { get; private set; }
        public List<object?> ClosedWindows { get; } = new();
        public bool EditorResult { get; set; }
        public int EditorCalls { get; private set; }

        public void ShowLoginWindow() { }
        public void ShowMainWindow(UserInfo user) => MainWindowUser = user;
        public bool ShowStudentEditor(Student? student) { EditorCalls++; return EditorResult; }
        public void Close(object? window) => ClosedWindows.Add(window);
    }

    private sealed class FakeMessages : IMessageService
    {
        public bool ConfirmAnswer { get; set; } = true;
        public void ShowInfo(string message) { }
        public bool Confirm(string message) => ConfirmAnswer;
    }

    private static readonly UserInfo Admin = new() { RealName = "Admin", Role = UserRole.Admin };
    private static readonly UserInfo Teacher = new() { RealName = "Teacher Li", Role = UserRole.Teacher };

    // ---------------- LoginViewModel ----------------

    [Fact]
    public void Login_button_needs_user_name_and_password()
    {
        var vm = new LoginViewModel(new FakeUserBll(), new FakeNavigator());
        Assert.False(vm.LoginCommand.CanExecute(null));

        vm.UserName = "admin";
        vm.Password = "x";
        Assert.True(vm.LoginCommand.CanExecute(null));
    }

    [Fact]
    public void Successful_login_opens_main_window_and_closes_login_window()
    {
        var navigator = new FakeNavigator();
        var vm = new LoginViewModel(new FakeUserBll(), navigator) { UserName = "admin", Password = "123456" };
        var loginWindow = new object();

        vm.LoginCommand.Execute(loginWindow);

        Assert.Equal("admin", navigator.MainWindowUser?.UserName);
        Assert.Same(loginWindow, navigator.ClosedWindows.Single());
        Assert.Equal("", vm.ErrorMessage);
    }

    [Fact]
    public void Failed_login_shows_the_message_and_stays()
    {
        var navigator = new FakeNavigator();
        var vm = new LoginViewModel(new FakeUserBll(), navigator) { UserName = "admin", Password = "wrong" };

        vm.LoginCommand.Execute(null);

        Assert.Equal("User name or password is incorrect.", vm.ErrorMessage);
        Assert.Null(navigator.MainWindowUser);
        Assert.Empty(navigator.ClosedWindows);
    }

    // ---------------- PagerViewModel ----------------

    [Fact]
    public void Pager_calculates_pages_and_raises_PageChanged()
    {
        var pager = new PagerViewModel(pageSize: 10);
        pager.Update(totalCount: 35);
        var changes = 0;
        pager.PageChanged += (_, _) => changes++;

        Assert.Equal(4, pager.PageCount);
        Assert.False(pager.PrevCommand.CanExecute(null));

        pager.NextCommand.Execute(null);
        Assert.Equal(2, pager.PageIndex);
        Assert.Equal(1, changes);

        pager.LastCommand.Execute(null);
        Assert.Equal(4, pager.PageIndex);
        Assert.False(pager.NextCommand.CanExecute(null));
        Assert.Equal("Page 4 / 4", pager.PageInfo);
    }

    [Theory]
    [InlineData("3", true)]
    [InlineData("1", false)] // already on page 1
    [InlineData("9", false)] // out of range
    [InlineData("x", false)]
    public void Pager_GoCommand_validates_the_typed_page(string text, bool expected)
    {
        var pager = new PagerViewModel(10);
        pager.Update(35);

        pager.GotoPageText = text;

        Assert.Equal(expected, pager.GoCommand.CanExecute(null));
    }

    // ---------------- MainViewModel ----------------

    [Fact]
    public void Main_page_loads_the_first_page_and_pages_through_the_data()
    {
        var vm = new MainViewModel(new FakeStudentBll(), new FakeMessages(), new FakeNavigator(), Admin);

        Assert.Equal(10, vm.Students.Count);
        Assert.Equal("Total: 23", vm.StatusText);

        vm.Pager.LastCommand.Execute(null);

        Assert.Equal(3, vm.Students.Count);
        Assert.Equal("Student 21", vm.Students[0].StudentName);
    }

    [Fact]
    public void Search_resets_to_page_one()
    {
        var vm = new MainViewModel(new FakeStudentBll(), new FakeMessages(), new FakeNavigator(), Admin);
        vm.Pager.NextCommand.Execute(null);

        vm.Keyword = "Student 2";
        vm.SearchCommand.Execute(null);

        Assert.Equal(1, vm.Pager.PageIndex);
        Assert.All(vm.Students, s => Assert.Contains("Student 2", s.StudentName));
    }

    [Fact]
    public void Teachers_cannot_delete()
    {
        var teacherVm = new MainViewModel(new FakeStudentBll(), new FakeMessages(), new FakeNavigator(), Teacher);
        var adminVm = new MainViewModel(new FakeStudentBll(), new FakeMessages(), new FakeNavigator(), Admin);

        Assert.False(teacherVm.DeleteCommand.CanExecute(teacherVm.Students[0]));
        Assert.True(adminVm.DeleteCommand.CanExecute(adminVm.Students[0]));
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public void Delete_asks_for_confirmation(bool confirm, int expectedDeletes)
    {
        var bll = new FakeStudentBll();
        var vm = new MainViewModel(bll, new FakeMessages { ConfirmAnswer = confirm }, new FakeNavigator(), Admin);

        vm.DeleteCommand.Execute(vm.Students[0]);

        Assert.Equal(expectedDeletes, bll.Deleted.Count);
    }

    [Fact]
    public void Add_reloads_only_when_the_editor_saved()
    {
        var bll = new FakeStudentBll();
        var navigator = new FakeNavigator { EditorResult = true };
        var vm = new MainViewModel(bll, new FakeMessages(), navigator, Admin);
        bll.Students.Insert(0, new Student { StudentId = 100, StudentName = "Newcomer" });

        vm.AddCommand.Execute(null);

        Assert.Equal(1, navigator.EditorCalls);
        Assert.Equal("Newcomer", vm.Students[0].StudentName);
        Assert.Equal("Total: 24", vm.StatusText);
    }

    // ---------------- StudentEditViewModel ----------------

    [Fact]
    public void Editor_prefills_a_new_student_with_defaults()
    {
        var vm = new StudentEditViewModel(new FakeStudentBll(), new FakeNavigator(), existing: null);

        Assert.Equal("Add student", vm.Title);
        Assert.Equal(1, vm.ClassId);
        Assert.True(vm.IsMale);
        Assert.False(vm.IsFemale);
    }

    [Fact]
    public void Editor_rejects_a_non_numeric_age_before_calling_the_BLL()
    {
        var bll = new FakeStudentBll();
        var vm = new StudentEditViewModel(bll, new FakeNavigator(), null) { AgeText = "abc" };

        vm.SaveCommand.Execute(null);

        Assert.Equal("Age must be a whole number.", vm.ErrorMessage);
        Assert.Null(bll.LastSaved);
    }

    [Fact]
    public void Editor_shows_the_BLL_error_and_stays_open()
    {
        var bll = new FakeStudentBll { NextSaveResult = OperationResult<int>.Fail("Student number S2025001 already exists.") };
        var navigator = new FakeNavigator();
        var vm = new StudentEditViewModel(bll, navigator, null) { StudentNo = "S2025001", StudentName = "X" };

        vm.SaveCommand.Execute(null);

        Assert.Equal("Student number S2025001 already exists.", vm.ErrorMessage);
        Assert.False(vm.Saved);
        Assert.Empty(navigator.ClosedWindows);
    }

    [Fact]
    public void Editor_saves_trimmed_values_and_closes()
    {
        var bll = new FakeStudentBll();
        var navigator = new FakeNavigator();
        var existing = bll.Students[0];
        var vm = new StudentEditViewModel(bll, navigator, existing) { StudentName = "  New Name  ", IsFemale = true };
        var window = new object();

        vm.SaveCommand.Execute(window);

        Assert.True(vm.Saved);
        Assert.Equal(existing.StudentId, bll.LastSaved!.StudentId);
        Assert.Equal("New Name", bll.LastSaved.StudentName);
        Assert.False(bll.LastSaved.IsMale);
        Assert.Same(window, navigator.ClosedWindows.Single());
    }
}
