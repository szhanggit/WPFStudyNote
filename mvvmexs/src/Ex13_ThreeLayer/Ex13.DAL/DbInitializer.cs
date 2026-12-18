using Ex13.Common;
using Microsoft.Data.Sqlite;

namespace Ex13.DAL;

/// <summary>Creates the tables if they do not exist and fills an empty database with demo data.</summary>
public static class DbInitializer
{
    /// <summary>Password of every seeded account.</summary>
    public const string DemoPassword = "123456";

    /// <summary>Number of seeded students (gives 4 pages with the default page size of 10).</summary>
    public const int SeedStudentCount = 35;

    public static void Initialize(SqliteHelper db)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(db.DatabasePath));
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

        db.ExecuteNonQuery("""
            CREATE TABLE IF NOT EXISTS Users (
                UserId        INTEGER PRIMARY KEY AUTOINCREMENT,
                UserName      TEXT NOT NULL UNIQUE,
                PasswordHash  TEXT NOT NULL,
                RealName      TEXT NOT NULL,
                Role          INTEGER NOT NULL,
                IsLocked      INTEGER NOT NULL DEFAULT 0,
                LastLoginTime TEXT NULL
            );
            CREATE TABLE IF NOT EXISTS Classes (
                ClassId   INTEGER PRIMARY KEY AUTOINCREMENT,
                ClassName TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Students (
                StudentId   INTEGER PRIMARY KEY AUTOINCREMENT,
                StudentNo   TEXT NOT NULL UNIQUE,
                StudentName TEXT NOT NULL,
                IsMale      INTEGER NOT NULL,
                Age         INTEGER NOT NULL,
                ClassId     INTEGER NOT NULL REFERENCES Classes(ClassId),
                Phone       TEXT NOT NULL DEFAULT '',
                IsDeleted   INTEGER NOT NULL DEFAULT 0
            );
            """);

        var userCount = Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM Users"));
        if (userCount == 0)
        {
            Seed(db);
        }
    }

    private static void Seed(SqliteHelper db)
    {
        // One transaction for all inserts: much faster, and all-or-nothing.
        using var connection = db.OpenConnection();
        using var transaction = connection.BeginTransaction();

        void Exec(string sql, params SqliteParameter[] ps)
        {
            using var cmd = SqliteHelper.CreateCommand(connection, sql, ps);
            cmd.Transaction = transaction;
            cmd.ExecuteNonQuery();
        }

        var hash = PasswordHasher.Hash(DemoPassword);
        const string insertUser = "INSERT INTO Users (UserName, PasswordHash, RealName, Role, IsLocked) VALUES (@u, @p, @r, @role, @locked)";
        Exec(insertUser, P("@u", "admin"), P("@p", hash), P("@r", "Administrator"), P("@role", 1), P("@locked", 0));
        Exec(insertUser, P("@u", "teacher"), P("@p", hash), P("@r", "Teacher Li"), P("@role", 2), P("@locked", 0));
        Exec(insertUser, P("@u", "frozen"), P("@p", hash), P("@r", "Frozen User"), P("@role", 2), P("@locked", 1));

        foreach (var name in new[] { "Class 1 (Computer Science)", "Class 2 (Computer Science)", "Class 3 (Mathematics)" })
        {
            Exec("INSERT INTO Classes (ClassName) VALUES (@n)", P("@n", name));
        }

        string[] firstNames = { "Wei", "Fang", "Lei", "Jing", "Tao", "Min", "Yang", "Li", "Hao", "Xin", "Bo", "Yan" };
        string[] lastNames = { "Wang", "Li", "Zhang", "Liu", "Chen", "Yang", "Zhao", "Huang" };
        for (var i = 1; i <= SeedStudentCount; i++)
        {
            Exec("""
                INSERT INTO Students (StudentNo, StudentName, IsMale, Age, ClassId, Phone)
                VALUES (@no, @name, @male, @age, @class, @phone)
                """,
                P("@no", $"S2025{i:000}"),
                P("@name", $"{firstNames[i % firstNames.Length]} {lastNames[i % lastNames.Length]}"),
                P("@male", i % 2),
                P("@age", 18 + i % 6),
                P("@class", 1 + i % 3),
                P("@phone", $"1380000{i:0000}"));
        }

        transaction.Commit();
    }

    private static SqliteParameter P(string name, object? value) => SqliteHelper.Param(name, value);
}
