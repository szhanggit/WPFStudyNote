namespace Ex04_CollectionBinding;

public class ClassInfo
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = "";
    public string Teacher { get; set; } = "";
    public int StudentCount { get; set; }

    // Without DisplayMemberPath or an ItemTemplate, a ListBox shows ToString().
    public override string ToString() => $"ClassInfo #{ClassId}";

    public static List<ClassInfo> GetClassList() => new()
    {
        new() { ClassId = 1, ClassName = "Class One", Teacher = "Ms. Li", StudentCount = 32 },
        new() { ClassId = 2, ClassName = "Class Two", Teacher = "Mr. Zhang", StudentCount = 28 },
        new() { ClassId = 3, ClassName = "Class Three", Teacher = "Ms. Wang", StudentCount = 35 },
        new() { ClassId = 4, ClassName = "Class Four", Teacher = "Mr. Zhao", StudentCount = 30 },
    };
}
