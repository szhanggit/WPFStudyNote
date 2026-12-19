using System.Windows;
using System.Windows.Controls;

namespace Ex05_AttachedPropertyBasics;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ShowPosition();
    }

    private void MoveButton_Click(object sender, RoutedEventArgs e)
    {
        // Read the attached values from the button, then write new ones.
        int cell = (Grid.GetRow(btnMove) * 3 + Grid.GetColumn(btnMove) + 1) % 6; // stay in rows 0-1
        Grid.SetRow(btnMove, cell / 3);
        Grid.SetColumn(btnMove, cell % 3);
        ShowPosition();
    }

    private void ShowPosition()
    {
        txtPos.Text =
            $"Grid.GetRow(btnMove)    = {Grid.GetRow(btnMove)}\n" +
            $"Grid.GetColumn(btnMove) = {Grid.GetColumn(btnMove)}\n" +
            $"btnMove.GetValue(Grid.RowProperty) = {btnMove.GetValue(Grid.RowProperty)}";
    }

    private void ListDescriptions_Click(object sender, RoutedEventArgs e)
    {
        lstDescriptions.Items.Clear();
        foreach (UIElement child in remarkPanel.Children)
        {
            var text = RemarkHelper.GetDescription(child);
            if (!string.IsNullOrEmpty(text))
                lstDescriptions.Items.Add($"{child.GetType().Name,-9}: {text}");
        }
    }
}
