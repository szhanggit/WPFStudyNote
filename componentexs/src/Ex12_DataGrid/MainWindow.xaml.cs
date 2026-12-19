using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace Ex12_DataGrid;

public partial class MainWindow : Window
{
    // ObservableCollection: rows added / removed in code appear in the grid at once.
    private readonly ObservableCollection<StudentInfo> _students = new(SampleData.GetStudents());

    public MainWindow()
    {
        InitializeComponent();
        dgStudents.ItemsSource = _students;
    }

    // ---------- grid properties ----------
    private void ChkAlt_Click(object sender, RoutedEventArgs e)
        => dgStudents.AlternationCount = chkAlt.IsChecked == true ? 2 : 0; // 0 → no alternating color

    private void CboLines_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgStudents is null) return;
        dgStudents.GridLinesVisibility = Enum.Parse<DataGridGridLinesVisibility>((string)((ComboBoxItem)cboLines.SelectedItem).Content);
    }

    private void CboUnit_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgStudents is null) return;
        dgStudents.SelectionUnit = Enum.Parse<DataGridSelectionUnit>((string)((ComboBoxItem)cboUnit.SelectedItem).Content);
    }

    // ---------- code changes ----------
    private void AddStudent_Click(object sender, RoutedEventArgs e)
    {
        int id = _students.Count == 0 ? 1001 : _students.Max(s => s.StuId) + 1;
        var s = new StudentInfo { StuId = id, StuName = $"New {id}", ClassId = 5 };
        _students.Add(s);
        dgStudents.SelectedItem = s;
        dgStudents.ScrollIntoView(s);
    }

    private void Rename_Click(object sender, RoutedEventArgs e)
    {
        if (dgStudents.SelectedItem is StudentInfo s)
        {
            s.StuName = s.StuName.EndsWith('*') ? s.StuName.TrimEnd('*') : s.StuName + "*";
            Log($"Renamed in code → \"{s.StuName}\" (the cell updates because StudentInfo raises PropertyChanged)");
        }
        else Log("Select a row first.");
    }

    private void ShowData_Click(object sender, RoutedEventArgs e)
    {
        foreach (var s in _students)
            Log($"{s.StuId} {s.StuName,-12} {s.Sex} class={s.ClassId} {s.Grade,-9} active={s.IsActive} {s.Birthday:yyyy-MM-dd}");
        Log("----");
    }

    // ---------- events ----------
    private void DgStudents_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (txtLog is null) return;
        if (dgStudents.SelectedItem is StudentInfo s) Log($"SelectedItem: {s.StuId} {s.StuName}");
        else if (dgStudents.SelectionUnit != DataGridSelectionUnit.FullRow) Log($"SelectedCells: {dgStudents.SelectedCells.Count}");
    }

    private void DgStudents_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        => Log($"BeginningEdit: column \"{e.Column.Header}\", row {e.Row.GetIndex()}");

    private void DgStudents_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
    {
        // Validation example: a name may not be empty.
        if (e.EditAction == DataGridEditAction.Commit && e.Column.Header as string == "Name"
            && e.EditingElement is TextBox tb && string.IsNullOrWhiteSpace(tb.Text))
        {
            e.Cancel = true; // stay in edit mode
            Log("CellEditEnding: name cannot be empty - edit cancelled");
            return;
        }
        Log($"CellEditEnding: {e.EditAction} \"{e.Column.Header}\"");
    }

    private void Hyperlink_Click(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is Hyperlink { NavigateUri: { } uri })
            Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
    }

    private void BtnEdit_Click(object sender, RoutedEventArgs e)
    {
        // The tutorial: read the row's id from the button's Tag, then open an edit window.
        // The empty "new item" row at the bottom has no student: its Tag is not an int.
        if (((Button)sender).Tag is not int stuId) return;
        var s = _students.First(x => x.StuId == stuId);
        var win = new EditStudentWindow(s) { Owner = this };
        if (win.ShowDialog() == true) Log($"Edited {stuId} in a dialog → {s.StuName}");
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (((Button)sender).Tag is not StudentInfo s) return; // the "new item" row
        if (MessageBox.Show(this, $"Delete {s.StuName}?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            _students.Remove(s);
            Log($"Deleted {s.StuId}");
        }
    }

    private void Log(string text)
    {
        txtLog.AppendText(text + Environment.NewLine);
        txtLog.ScrollToEnd();
    }
}
