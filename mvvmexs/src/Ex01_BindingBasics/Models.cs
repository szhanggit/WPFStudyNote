namespace Ex01_BindingBasics;

/// <summary>
/// A plain .NET object used as a binding source from C# code.
/// </summary>
public class UserInfo
{
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
}

/// <summary>
/// A plain .NET object used as a DataContext.
/// It does NOT implement INotifyPropertyChanged, so changes made in code are
/// invisible to the UI. Ex02 fixes exactly this problem.
/// </summary>
public class PlainPerson
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public List<string> Hobbies { get; set; } = new();
    public List<PlainPerson> Friends { get; set; } = new();
}
