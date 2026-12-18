using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Ex01_BindingBasics;

/// <summary>
/// Ex01 deliberately uses code-behind. It shows how bindings work on their own,
/// before ViewModels are introduced in Ex02.
/// </summary>
public partial class MainWindow : Window
{
    private readonly PlainPerson _person;

    public MainWindow()
    {
        InitializeComponent();

        // ---- 1. Element-to-element binding created in C# ----
        // The four parts of every binding:
        //   target object (txtTarget), target property (TextBox.TextProperty, must be a dependency property),
        //   source object (txtSource), path to the source property ("Text").
        var textBinding = new Binding(nameof(TextBox.Text))
        {
            Source = txtSource,
            Mode = BindingMode.TwoWay,
            UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        };
        // txtTarget.SetBinding(...) is a shortcut for the same call.
        BindingOperations.SetBinding(txtTarget, TextBox.TextProperty, textBinding);

        // ---- 2. Binding a control to a plain .NET object ----
        var user = new UserInfo { UserId = 101, UserName = "Lily" };
        lblUserName.SetBinding(ContentControl.ContentProperty, new Binding(nameof(UserInfo.UserName))
        {
            Source = user,
            Mode = BindingMode.OneWay
        });

        // ---- 3. DataContext ----
        _person = new PlainPerson
        {
            Name = "Tom",
            Age = 20,
            Hobbies = { "Reading", "Swimming", "Chess" },
            Friends =
            {
                new PlainPerson { Name = "Jerry", Age = 19 },
                new PlainPerson { Name = "Spike", Age = 22 }
            }
        };
        dataContextRoot.DataContext = _person;
    }

    private void ChangeName_Click(object sender, RoutedEventArgs e)
    {
        // The object really changes...
        _person.Name = "Changed at " + DateTime.Now.ToString("HH:mm:ss");

        // ...but no PropertyChanged event is raised, so the bound TextBlock/TextBox keep the old value.
        // (Note: when the *TextBox* updates Name, WPF itself performed the write, so it can refresh the
        //  other bindings. A write made by our own code is invisible to WPF.)
        actualValue.Text = $"Actual value of _person.Name in memory: \"{_person.Name}\"";
    }
}
