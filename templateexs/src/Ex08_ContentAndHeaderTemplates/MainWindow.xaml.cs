using System.Windows;

namespace Ex08_ContentAndHeaderTemplates;

public partial class MainWindow : Window
{
    private readonly StudentCard[] _students =
    {
        new() { Name = "Li Ming", ClassName = "Class 1", Score = 92, IsMonitor = true },
        new() { Name = "Han Mei", ClassName = "Class 2", Score = 85 },
        new() { Name = "Zhang San", ClassName = "Class 1", Score = 78 },
    };

    private int _index;
    private DataTemplate? _savedTemplate;

    public MainWindow()
    {
        InitializeComponent();
        ccStudent.Content = _students[0];
    }

    private void NextStudent_Click(object sender, RoutedEventArgs e)
    {
        _index = (_index + 1) % _students.Length;
        ccStudent.Content = _students[_index];
    }

    private void ToggleTemplate_Click(object sender, RoutedEventArgs e)
    {
        if (ccStudent.ContentTemplate is not null)
        {
            _savedTemplate = ccStudent.ContentTemplate;
            ccStudent.ContentTemplate = null;
            txtNoTemplate.Visibility = Visibility.Visible;
        }
        else
        {
            ccStudent.ContentTemplate = _savedTemplate;
            txtNoTemplate.Visibility = Visibility.Collapsed;
        }
    }
}
