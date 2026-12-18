using Ex13.Models;
using Microsoft.Data.Sqlite;
using static Ex13.DAL.SqliteHelper;

namespace Ex13.DAL;

/// <summary>Data access for Users. Only SQL and mapping, no business rules.</summary>
public class UserDal
{
    private readonly SqliteHelper _db;

    public UserDal(SqliteHelper db) => _db = db;

    public UserInfo? GetByUserName(string userName)
    {
        return _db.Query(
            "SELECT UserId, UserName, PasswordHash, RealName, Role, IsLocked, LastLoginTime FROM Users WHERE UserName = @u",
            Map,
            Param("@u", userName)).FirstOrDefault();
    }

    public void UpdateLastLoginTime(int userId, DateTime time)
    {
        _db.ExecuteNonQuery("UPDATE Users SET LastLoginTime = @t WHERE UserId = @id",
            Param("@t", time.ToString("O")), Param("@id", userId));
    }

    private static UserInfo Map(SqliteDataReader r) => new()
    {
        UserId = r.GetInt32(0),
        UserName = r.GetString(1),
        PasswordHash = r.GetString(2),
        RealName = r.GetString(3),
        Role = (UserRole)r.GetInt32(4),
        IsLocked = r.GetInt32(5) != 0,
        LastLoginTime = r.IsDBNull(6) ? null : DateTime.Parse(r.GetString(6))
    };
}
