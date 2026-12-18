using Ex13.Common;
using Ex13.Models;

namespace Ex13.BLL;

// The UI layer depends on these interfaces, not on the concrete classes.
// That lets unit tests give ViewModels fake implementations without a database.

public interface IUserBll
{
    /// <summary>Checks the credentials and the account state. Data = the logged-in user.</summary>
    OperationResult<UserInfo> Login(string userName, string password);
}

public interface IStudentBll
{
    PagedResult<Student> Query(StudentQuery query);
    Student? GetById(int studentId);
    IReadOnlyList<ClassInfo> GetClasses();

    /// <summary>Validates and inserts (StudentId == 0) or updates a student. Data = StudentId.</summary>
    OperationResult<int> Save(Student student);

    OperationResult Delete(int studentId);
}
