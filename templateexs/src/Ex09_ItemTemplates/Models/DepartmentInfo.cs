namespace Ex09_ItemTemplates.Models;

/// <summary>The tutorial's DepartmentInfo model.</summary>
public class DepartmentInfo
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
    /// <summary>Short code (the tutorial uses the pinyin initials, "PYNo").</summary>
    public string PYNo { get; set; } = "";
    public int StudentCount { get; set; }

    public static List<DepartmentInfo> Sample() => new()
    {
        new() { DepartmentId = 1, DepartmentName = "Computer Science", PYNo = "CS", StudentCount = 320 },
        new() { DepartmentId = 2, DepartmentName = "Art", PYNo = "ART", StudentCount = 140 },
        new() { DepartmentId = 3, DepartmentName = "History", PYNo = "HIS", StudentCount = 95 },
        new() { DepartmentId = 4, DepartmentName = "Mathematics", PYNo = "MATH", StudentCount = 210 },
        new() { DepartmentId = 5, DepartmentName = "Physics", PYNo = "PHY", StudentCount = 180 },
        new() { DepartmentId = 6, DepartmentName = "Chemistry", PYNo = "CHEM", StudentCount = 160 },
    };
}
