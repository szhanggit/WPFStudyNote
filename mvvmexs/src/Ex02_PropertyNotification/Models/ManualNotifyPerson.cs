using System.ComponentModel;

namespace Ex02_PropertyNotification.Models;

/// <summary>
/// Step 1: implement INotifyPropertyChanged by hand (the way the tutorial starts).
/// Every setter must raise PropertyChanged with the property name.
/// Writing the name as a string literal is error-prone: rename the property and forget the
/// string, and the UI silently stops updating. ViewModelBase fixes that with [CallerMemberName].
/// </summary>
public class ManualNotifyPerson : INotifyPropertyChanged
{
    private string _name = "Manual Tom";

    public string Name
    {
        get { return _name; }
        set
        {
            _name = value;
            OnPropertyChanged("Name");
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
