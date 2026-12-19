using System.Collections.ObjectModel;

namespace Ex13_SelectorsAndHierarchical;

// ---------- Chat messages (template selector) ----------
public class ChatMessage
{
    public string Sender { get; set; } = "";
    public string Text { get; set; } = "";
    public bool IsMine { get; set; }
    public bool IsSystem { get; set; }
    public DateTime Time { get; set; }
}

// ---------- Heterogeneous items (implicit templates by type) ----------
public abstract class Member { public string Name { get; set; } = ""; }
public class Teacher : Member { public string Subject { get; set; } = ""; }
public class Pupil : Member { public int Grade { get; set; } }

// ---------- Tree (hierarchical templates) ----------
public class School
{
    public string Name { get; set; } = "";
    public ObservableCollection<Department> Departments { get; } = new();
}

public class Department
{
    public string Name { get; set; } = "";
    public ObservableCollection<ClassInfo> Classes { get; } = new();
}

public class ClassInfo
{
    public string Name { get; set; } = "";
    public int StudentCount { get; set; }
}

// ---------- Menu from data ----------
public class MenuNode
{
    public string Header { get; set; } = "";
    public List<MenuNode> Children { get; } = new();
}
