namespace Ex05_DataTemplatesInBinding;

public class ClassInfo
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = "";
    public string Teacher { get; set; } = "";
    public int StudentCount { get; set; }
    public List<string> Students { get; set; } = new();
}

// Three unrelated types for the "implicit templates by DataType" demo.
public class Teacher
{
    public string Name { get; set; } = "";
    public string Subject { get; set; } = "";
}

public class Student
{
    public string Name { get; set; } = "";
    public int Grade { get; set; }
}

public class Notice
{
    public string Text { get; set; } = "";
    public DateTime Date { get; set; }
}

public static class SampleData
{
    public static List<ClassInfo> Classes() => new()
    {
        new() { ClassId = 1, ClassName = "Class One", Teacher = "Ms. Li", StudentCount = 32, Students = { "Li Ming", "Han Mei", "Zhou Jie" } },
        new() { ClassId = 2, ClassName = "Class Two", Teacher = "Mr. Zhang", StudentCount = 28, Students = { "Zhang San", "Li Si" } },
        new() { ClassId = 3, ClassName = "Class Three", Teacher = "Ms. Wang", StudentCount = 35, Students = { "Wang Wu", "Zhao Liu", "Sun Qi", "Qian Ba" } },
    };

    public static List<object> MixedFeed() => new()
    {
        new Notice { Text = "School opens on Monday", Date = new DateTime(2026, 9, 1) },
        new Teacher { Name = "Ms. Li", Subject = "Math" },
        new Student { Name = "Li Ming", Grade = 3 },
        new Student { Name = "Han Mei", Grade = 2 },
        new Teacher { Name = "Mr. Zhang", Subject = "Physics" },
        new Notice { Text = "Sports day next Friday", Date = new DateTime(2026, 9, 18) },
    };
}
