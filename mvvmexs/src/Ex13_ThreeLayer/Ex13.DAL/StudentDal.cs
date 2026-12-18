using Ex13.Models;
using Microsoft.Data.Sqlite;
using static Ex13.DAL.SqliteHelper;

namespace Ex13.DAL;

/// <summary>Data access for Students.</summary>
public class StudentDal
{
    private const string SelectColumns = """
        SELECT s.StudentId, s.StudentNo, s.StudentName, s.IsMale, s.Age, s.ClassId, c.ClassName, s.Phone, s.IsDeleted
        FROM Students s
        JOIN Classes c ON c.ClassId = s.ClassId
        """;

    // "@kw IS NULL OR ..." makes a condition optional with a single SQL statement.
    private const string Where = """
        WHERE s.IsDeleted = 0
          AND (@kw IS NULL OR s.StudentName LIKE @kw OR s.StudentNo LIKE @kw)
          AND (@classId IS NULL OR s.ClassId = @classId)
        """;

    private readonly SqliteHelper _db;

    public StudentDal(SqliteHelper db) => _db = db;

    /// <summary>One page of students plus the total count (two queries with the same WHERE).</summary>
    public PagedResult<Student> GetPaged(StudentQuery query)
    {
        var pageIndex = Math.Max(1, query.PageIndex);
        var pageSize = Math.Max(1, query.PageSize);
        var keyword = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        var classId = query.ClassId is > 0 ? query.ClassId : null;

        var total = Convert.ToInt32(_db.ExecuteScalar(
            $"SELECT COUNT(*) FROM Students s {Where}",
            Param("@kw", keyword), Param("@classId", classId)));

        var items = _db.Query(
            $"{SelectColumns} {Where} ORDER BY s.StudentId LIMIT @size OFFSET @offset",
            Map,
            Param("@kw", keyword), Param("@classId", classId),
            Param("@size", pageSize), Param("@offset", (pageIndex - 1) * pageSize));

        return new PagedResult<Student>(items, total, pageIndex, pageSize);
    }

    public Student? GetById(int studentId)
    {
        return _db.Query($"{SelectColumns} WHERE s.StudentId = @id", Map, Param("@id", studentId)).FirstOrDefault();
    }

    public bool ExistsStudentNo(string studentNo, int excludeStudentId = 0)
    {
        var count = Convert.ToInt32(_db.ExecuteScalar(
            "SELECT COUNT(*) FROM Students WHERE StudentNo = @no AND StudentId <> @id",
            Param("@no", studentNo), Param("@id", excludeStudentId)));
        return count > 0;
    }

    /// <summary>Inserts a student and returns the new StudentId.</summary>
    public int Insert(Student s)
    {
        using var connection = _db.OpenConnection();
        using var command = CreateCommand(connection, """
            INSERT INTO Students (StudentNo, StudentName, IsMale, Age, ClassId, Phone)
            VALUES (@no, @name, @male, @age, @classId, @phone);
            SELECT last_insert_rowid();
            """, Parameters(s));
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public int Update(Student s)
    {
        var ps = Parameters(s).Append(Param("@id", s.StudentId)).ToArray();
        return _db.ExecuteNonQuery("""
            UPDATE Students
            SET StudentNo = @no, StudentName = @name, IsMale = @male, Age = @age, ClassId = @classId, Phone = @phone
            WHERE StudentId = @id
            """, ps);
    }

    /// <summary>"Soft delete": the row stays in the table but is hidden from all queries.</summary>
    public int SoftDelete(int studentId)
    {
        return _db.ExecuteNonQuery("UPDATE Students SET IsDeleted = 1 WHERE StudentId = @id", Param("@id", studentId));
    }

    private static SqliteParameter[] Parameters(Student s) => new[]
    {
        Param("@no", s.StudentNo),
        Param("@name", s.StudentName),
        Param("@male", s.IsMale ? 1 : 0),
        Param("@age", s.Age),
        Param("@classId", s.ClassId),
        Param("@phone", s.Phone ?? "")
    };

    private static Student Map(SqliteDataReader r) => new()
    {
        StudentId = r.GetInt32(0),
        StudentNo = r.GetString(1),
        StudentName = r.GetString(2),
        IsMale = r.GetInt32(3) != 0,
        Age = r.GetInt32(4),
        ClassId = r.GetInt32(5),
        ClassName = r.GetString(6),
        Phone = r.GetString(7),
        IsDeleted = r.GetInt32(8) != 0
    };
}
