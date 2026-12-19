using System.Collections.ObjectModel;
using System.Windows;

namespace Ex06_PropertyTriggers;

public record Student(string Name, int Score, string Gender)
{
    // DataTriggers compare with a fixed Value, so expose the conditions as properties.
    public bool Passed => Score >= 60;
    public bool IsTop => Score >= 90;
}

public partial class MainWindow : Window
{
    private static readonly string[] Names = { "Li Ming", "Han Mei", "Zhang San", "Li Si", "Wang Wu", "Zhao Liu", "Sun Qi" };
    private readonly ObservableCollection<Student> _students = new();
    private readonly Random _random = new(7);

    public MainWindow()
    {
        InitializeComponent();
        lstStudents.ItemsSource = _students;
        RandomScores_Click(this, new RoutedEventArgs());
    }

    private void RandomScores_Click(object sender, RoutedEventArgs e)
    {
        _students.Clear();
        foreach (var name in Names)
            _students.Add(new Student(name, _random.Next(35, 101), _random.Next(2) == 0 ? "M" : "F"));
    }
}
