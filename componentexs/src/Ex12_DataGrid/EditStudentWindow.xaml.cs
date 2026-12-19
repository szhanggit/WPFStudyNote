using System.Windows;

namespace Ex12_DataGrid;

/// <summary>A small dialog that edits a copy of the values and writes them back only on OK.</summary>
public partial class EditStudentWindow : Window
{
    private readonly StudentInfo _student;

    public EditStudentWindow(StudentInfo student)
    {
        InitializeComponent();
        _student = student;
        txtId.Text = student.StuId.ToString();
        txtName.Text = student.StuName;
        cboClass.SelectedValue = student.ClassId;
        Loaded += (_, _) => { txtName.Focus(); txtName.SelectAll(); };
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show(this, "Name cannot be empty.");
            return;
        }
        _student.StuName = txtName.Text.Trim();
        if (cboClass.SelectedValue is int id) _student.ClassId = id;
        DialogResult = true; // closes the dialog; ShowDialog() returns true
    }
}
