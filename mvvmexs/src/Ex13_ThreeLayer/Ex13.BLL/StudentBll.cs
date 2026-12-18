using System.Text.RegularExpressions;
using Ex13.Common;
using Ex13.DAL;
using Ex13.Models;

namespace Ex13.BLL;

public class StudentBll : IStudentBll
{
    public const int MinAge = 15;
    public const int MaxAge = 60;

    private static readonly Regex StudentNoPattern = new(@"^S\d{7}$");
    private static readonly Regex PhonePattern = new(@"^\d{6,15}$");

    private readonly StudentDal _studentDal;
    private readonly ClassDal _classDal;

    public StudentBll(StudentDal studentDal, ClassDal classDal)
    {
        _studentDal = studentDal;
        _classDal = classDal;
    }

    public PagedResult<Student> Query(StudentQuery query) => _studentDal.GetPaged(query);

    public Student? GetById(int studentId) => _studentDal.GetById(studentId);

    public IReadOnlyList<ClassInfo> GetClasses() => _classDal.GetAll();

    public OperationResult<int> Save(Student student)
    {
        // ---- 1. Validation: the BLL is the final authority, even if the UI already checked ----
        var error = Validate(student);
        if (error != null) return OperationResult<int>.Fail(error);

        if (_studentDal.ExistsStudentNo(student.StudentNo, student.StudentId))
        {
            return OperationResult<int>.Fail($"Student number {student.StudentNo} already exists.");
        }

        // ---- 2. Persist ----
        if (student.StudentId == 0)
        {
            var newId = _studentDal.Insert(student);
            return OperationResult<int>.Ok(newId, "Student added.");
        }

        var rows = _studentDal.Update(student);
        return rows == 1
            ? OperationResult<int>.Ok(student.StudentId, "Student updated.")
            : OperationResult<int>.Fail("The student no longer exists.");
    }

    public OperationResult Delete(int studentId)
    {
        return _studentDal.SoftDelete(studentId) == 1
            ? OperationResult.Ok("Student deleted.")
            : OperationResult.Fail("The student no longer exists.");
    }

    /// <summary>Returns the first error message, or null when the student is valid.</summary>
    public static string? Validate(Student s)
    {
        if (string.IsNullOrWhiteSpace(s.StudentNo) || !StudentNoPattern.IsMatch(s.StudentNo))
            return "Student number must look like S2025001 (S + 7 digits).";
        if (string.IsNullOrWhiteSpace(s.StudentName))
            return "Student name is required.";
        if (s.StudentName.Length > 20)
            return "Student name can have at most 20 characters.";
        if (s.Age < MinAge || s.Age > MaxAge)
            return $"Age must be between {MinAge} and {MaxAge}.";
        if (s.ClassId <= 0)
            return "Please choose a class.";
        if (!string.IsNullOrEmpty(s.Phone) && !PhonePattern.IsMatch(s.Phone))
            return "Phone must contain 6 to 15 digits.";
        return null;
    }
}
