using Ex13.BLL;
using Ex13.DAL;
using Ex13.Models;
using Xunit;

namespace Tests.Integration.DataLayer;

/// <summary>
/// The real BLL and DAL against a real SQLite file: checks the SQL, the mapping,
/// the paging and the business rules together. No UI involved.
/// </summary>
public sealed class DataLayerTests : IDisposable
{
    private readonly TempDatabase _tempDb = new();
    private readonly SqliteHelper _db;
    private readonly StudentDal _studentDal;
    private readonly IStudentBll _studentBll;
    private readonly IUserBll _userBll;

    public DataLayerTests()
    {
        _db = new SqliteHelper(_tempDb.Path);
        DbInitializer.Initialize(_db);
        _studentDal = new StudentDal(_db);
        _studentBll = new StudentBll(_studentDal, new ClassDal(_db));
        _userBll = new UserBll(new UserDal(_db));
    }

    public void Dispose() => _tempDb.Dispose();

    private static Student NewStudent(string no = "S2099001") => new()
    {
        StudentNo = no,
        StudentName = "Test Student",
        IsMale = false,
        Age = 20,
        ClassId = 2,
        Phone = "13900000000"
    };

    // ---------------- DbInitializer ----------------

    [Fact]
    public void Initialize_creates_and_seeds_the_database()
    {
        var page = _studentBll.Query(new StudentQuery { PageSize = 100 });

        Assert.Equal(DbInitializer.SeedStudentCount, page.TotalCount);
        Assert.Equal(3, _studentBll.GetClasses().Count);
    }

    [Fact]
    public void Initialize_twice_does_not_seed_twice()
    {
        DbInitializer.Initialize(_db);

        Assert.Equal(DbInitializer.SeedStudentCount, _studentBll.Query(new StudentQuery()).TotalCount);
    }

    // ---------------- Paging and filtering (DAL SQL) ----------------

    [Fact]
    public void Paging_returns_the_requested_slice_and_the_total()
    {
        var last = _studentBll.Query(new StudentQuery { PageIndex = 4, PageSize = 10 });

        Assert.Equal(35, last.TotalCount);
        Assert.Equal(4, last.PageCount);
        Assert.Equal(5, last.Items.Count);
        Assert.Equal("S2025031", last.Items[0].StudentNo);
    }

    [Fact]
    public void Keyword_matches_student_number_or_name()
    {
        var byNo = _studentBll.Query(new StudentQuery { Keyword = "S2025007" });
        Assert.Equal("S2025007", Assert.Single(byNo.Items).StudentNo);

        var byName = _studentBll.Query(new StudentQuery { Keyword = "Wang", PageSize = 100 });
        Assert.NotEmpty(byName.Items);
        Assert.All(byName.Items, s => Assert.Contains("Wang", s.StudentName));
    }

    [Fact]
    public void Class_filter_and_class_name_join_work()
    {
        var result = _studentBll.Query(new StudentQuery { ClassId = 3, PageSize = 100 });

        Assert.NotEmpty(result.Items);
        Assert.All(result.Items, s =>
        {
            Assert.Equal(3, s.ClassId);
            Assert.Equal("Class 3 (Mathematics)", s.ClassName);
        });
    }

    // ---------------- CRUD through the BLL ----------------

    [Fact]
    public void Insert_update_and_soft_delete_round_trip()
    {
        var saved = _studentBll.Save(NewStudent());
        Assert.True(saved.Success, saved.Message);
        var id = saved.Data;

        var loaded = _studentBll.GetById(id)!;
        Assert.Equal("Test Student", loaded.StudentName);
        Assert.False(loaded.IsMale);
        Assert.Equal("Class 2 (Computer Science)", loaded.ClassName);

        loaded.StudentName = "Renamed";
        loaded.Age = 30;
        Assert.True(_studentBll.Save(loaded).Success);
        Assert.Equal("Renamed", _studentBll.GetById(id)!.StudentName);

        Assert.True(_studentBll.Delete(id).Success);
        Assert.True(_studentBll.GetById(id)!.IsDeleted);                               // row still exists...
        Assert.Empty(_studentBll.Query(new StudentQuery { Keyword = "Renamed" }).Items); // ...but is hidden
    }

    [Fact]
    public void Duplicate_student_number_is_rejected()
    {
        var result = _studentBll.Save(NewStudent(no: "S2025001")); // exists in the seed data

        Assert.False(result.Success);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public void Updating_a_student_may_keep_its_own_number()
    {
        var existing = _studentBll.GetById(1)!;
        existing.Phone = "13711112222";

        Assert.True(_studentBll.Save(existing).Success);
    }

    [Theory]
    [InlineData("X123", "Test", 20, "Student number")]
    [InlineData("S2099002", "", 20, "name is required")]
    [InlineData("S2099003", "Test", 99, "Age must be")]
    public void Invalid_students_are_rejected_before_reaching_the_database(string no, string name, int age, string expected)
    {
        var student = NewStudent(no);
        student.StudentName = name;
        student.Age = age;

        var result = _studentBll.Save(student);

        Assert.False(result.Success);
        Assert.Contains(expected, result.Message);
        Assert.Equal(35, _studentBll.Query(new StudentQuery()).TotalCount);
    }

    // ---------------- Login ----------------

    [Fact]
    public void Login_succeeds_and_records_the_login_time()
    {
        var result = _userBll.Login("admin", DbInitializer.DemoPassword);

        Assert.True(result.Success);
        Assert.Equal(UserRole.Admin, result.Data!.Role);
        Assert.NotNull(new UserDal(_db).GetByUserName("admin")!.LastLoginTime);
    }

    [Theory]
    [InlineData("admin", "wrong", "incorrect")]
    [InlineData("nobody", "123456", "incorrect")]
    [InlineData("frozen", "123456", "locked")]
    [InlineData("", "", "Please enter")]
    public void Login_fails_with_a_helpful_message(string user, string password, string expected)
    {
        var result = _userBll.Login(user, password);

        Assert.False(result.Success);
        Assert.Contains(expected, result.Message);
    }
}
