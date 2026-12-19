namespace Ex11_SelectorControls;

public class ClassInfo
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = "";
    public override string ToString() => $"ClassInfo {ClassId}"; // shown when no DisplayMemberPath is set
}

public class StudentInfo
{
    public int StuId { get; set; }
    public string StuName { get; set; } = "";
    public string Sex { get; set; } = "";
    public int ClassId { get; set; }
    public string Phone { get; set; } = "";
}

public static class SampleData
{
    public static List<ClassInfo> GetClassList() => new()
    {
        new() { ClassId = 5, ClassName = "Class 1, Grade 1" },
        new() { ClassId = 6, ClassName = "Class 2, Grade 1" },
        new() { ClassId = 7, ClassName = "Class 1, Grade 2" },
        new() { ClassId = 8, ClassName = "Class 2, Grade 2" },
        new() { ClassId = 9, ClassName = "Class 1, Grade 3" },
    };

    public static List<StudentInfo> GetStudentList() => new()
    {
        new() { StuId = 1001, StuName = "Li Ming", Sex = "M", ClassId = 5, Phone = "138-0000-1001" },
        new() { StuId = 1002, StuName = "Han Mei", Sex = "F", ClassId = 5, Phone = "138-0000-1002" },
        new() { StuId = 1003, StuName = "Zhang San", Sex = "M", ClassId = 6, Phone = "138-0000-1003" },
        new() { StuId = 1004, StuName = "Wang Hong", Sex = "F", ClassId = 7, Phone = "138-0000-1004" },
        new() { StuId = 1005, StuName = "Liu Li", Sex = "F", ClassId = 8, Phone = "138-0000-1005" },
        new() { StuId = 1006, StuName = "Zhao Liu", Sex = "M", ClassId = 9, Phone = "138-0000-1006" },
    };
}
