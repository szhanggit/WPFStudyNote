using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace Ex10_CellTemplates;

/// <summary>true when the score is 60 or more. Used by a DataTrigger in tab 3.</summary>
public class PassConverter : IValueConverter
{
    public static readonly PassConverter Instance = new();
    public object Convert(object value, Type t, object p, CultureInfo c) => (int)value >= 60;
    public object ConvertBack(object value, Type t, object p, CultureInfo c) => throw new NotSupportedException();
}

public partial class MainWindow : Window
{
    private readonly List<Student> _students2 = Student.Sample();

    public MainWindow()
    {
        InitializeComponent();
        lv1.ItemsSource = Student.Sample();
        lv2.ItemsSource = _students2;
        dg.ItemsSource = Student.Sample();
    }

    // ---- Tab 1: the tutorial's approach - find the CheckBoxes in the visual tree ----
    private void GetChecked1_Click(object sender, RoutedEventArgs e)
    {
        var ids = FindVisualChildren<CheckBox>(lv1)
            .Where(cb => cb.Name == "chk" && cb.IsChecked == true)
            .Select(cb => cb.Tag)
            .ToList();
        txtChecked1.Text = ids.Count == 0 ? "(none)" : "StuId: " + string.Join(", ", ids);
    }

    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T t) yield return t;
            foreach (var grandChild in FindVisualChildren<T>(child)) yield return grandChild;
        }
    }

    // ---- Tab 2: data-driven ----
    private void ChkAll2_Click(object sender, RoutedEventArgs e)
    {
        bool value = chkAll2.IsChecked == true;
        foreach (var s in _students2) s.IsChecked = value; // INotifyPropertyChanged updates the rows
    }

    private void GetChecked2_Click(object sender, RoutedEventArgs e)
    {
        var names = _students2.Where(s => s.IsChecked).Select(s => s.StuName).ToList();
        txtChecked2.Text = names.Count == 0 ? "(none)" : string.Join(", ", names);
    }
}
