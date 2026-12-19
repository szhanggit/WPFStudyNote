using System.Windows;
using System.Windows.Data;

namespace Ex02_CustomDependencyProperty;

public partial class MainWindow : Window
{
    // Part 3: declaration and registration in one statement (what the "propdp" snippet generates).
    // Slider.Value is a double, so the binding converts between double and int for us.
    public static readonly DependencyProperty ClickCountProperty = DependencyProperty.Register(
        nameof(ClickCount), typeof(int), typeof(MainWindow), new PropertyMetadata(0));

    public int ClickCount
    {
        get => (int)GetValue(ClickCountProperty);
        set => SetValue(ClickCountProperty, value);
    }

    private readonly UserInfo _userInfo = new() { UserId = 101 };
    private readonly UserInfo _dpUser = new() { UserName = "Zhang San" };
    private readonly PlainUser _plainUser = new() { UserName = "Zhang San" };
    private int _renames;

    public MainWindow()
    {
        InitializeComponent();

        // Part 1 - the tutorial's code: bind userInfo.UserName (target) to lblInfo.Content (source).
        Binding bind1 = new Binding("Content");
        bind1.Source = lblInfo;           // source object
        bind1.Mode = BindingMode.OneWay;  // source -> target
        BindingOperations.SetBinding(_userInfo, UserInfo.UserNameProperty, bind1);

        // Part 2
        dpPanel.DataContext = _dpUser;
        plainPanel.DataContext = _plainUser;
    }

    private void ReadUserInfo_Click(object sender, RoutedEventArgs e)
    {
        txtRead.Text = $"userInfo.UserId = {_userInfo.UserId}, userInfo.UserName = \"{_userInfo.UserName}\"  (we never assigned it in code)";
    }

    private void SetBoth_Click(object sender, RoutedEventArgs e)
    {
        _renames++;
        _dpUser.UserName = $"Wang Wu #{_renames}";
        _plainUser.UserName = $"Wang Wu #{_renames}";
    }

    private void Increment_Click(object sender, RoutedEventArgs e) => ClickCount++;
}
