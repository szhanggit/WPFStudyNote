namespace Ex04_Collections.Models;

/// <summary>
/// A model that is edited directly in the UI (the detail form), so it also needs change notification;
/// otherwise the list would not show the new name after editing. We reuse ViewModelBase for that.
/// </summary>
public class Student : ViewModelBase
{
    private string _name = "";
    private int _age;
    private string _className = "";

    public int Id { get; init; }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public int Age
    {
        get => _age;
        set => SetProperty(ref _age, value);
    }

    public string ClassName
    {
        get => _className;
        set => SetProperty(ref _className, value);
    }
}
