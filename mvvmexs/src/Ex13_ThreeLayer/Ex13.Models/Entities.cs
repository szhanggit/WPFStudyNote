namespace Ex13.Models;

public enum UserRole
{
    Admin = 1,
    Teacher = 2
}

/// <summary>Maps to table Users.</summary>
public class UserInfo
{
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string RealName { get; set; } = "";
    public UserRole Role { get; set; }
    /// <summary>A locked ("frozen") account cannot log in.</summary>
    public bool IsLocked { get; set; }
    public DateTime? LastLoginTime { get; set; }
}

/// <summary>Maps to table Classes.</summary>
public class ClassInfo
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = "";

    public override string ToString() => ClassName;
}

/// <summary>Maps to table Students (ClassName comes from a JOIN with Classes).</summary>
public class Student
{
    public int StudentId { get; set; }
    public string StudentNo { get; set; } = "";
    public string StudentName { get; set; } = "";
    public bool IsMale { get; set; } = true;
    public int Age { get; set; }
    public int ClassId { get; set; }
    public string ClassName { get; set; } = "";
    public string Phone { get; set; } = "";
    public bool IsDeleted { get; set; }

    public string GenderText => IsMale ? "Male" : "Female";
}
