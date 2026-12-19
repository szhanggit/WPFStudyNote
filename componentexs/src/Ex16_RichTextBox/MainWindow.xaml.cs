using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Navigation;
using Microsoft.Win32;

namespace Ex16_RichTextBox;

public partial class MainWindow : Window
{
    private byte[]? _saved;
    private string _savedFormat = DataFormats.Rtf;

    public MainWindow()
    {
        InitializeComponent();
        foreach (var name in new[] { "Segoe UI", "Consolas", "Times New Roman", "Microsoft YaHei", "SimSun" })
            cboFont.Items.Add(name);
    }

    private string SelectedFormat => (string)((ComboBoxItem)cboFormat.SelectedItem).Content switch
    {
        "Xaml" => DataFormats.Xaml,
        "Text" => DataFormats.Text,
        _ => DataFormats.Rtf,
    };

    /// <summary>A TextRange spanning the whole document.</summary>
    private TextRange WholeDocument => new(rtb.Document.ContentStart, rtb.Document.ContentEnd);

    // ---------- formatting the selection ----------
    private void Red_Click(object sender, RoutedEventArgs e)
        => rtb.Selection.ApplyPropertyValue(TextElement.ForegroundProperty, Brushes.Red);

    private void Highlight_Click(object sender, RoutedEventArgs e)
        => rtb.Selection.ApplyPropertyValue(TextElement.BackgroundProperty, Brushes.Yellow);

    private void CboFont_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (cboFont.SelectedItem is string font)
        {
            rtb.Selection.ApplyPropertyValue(TextElement.FontFamilyProperty, new FontFamily(font));
            rtb.Focus();
        }
    }

    private void Rtb_SelectionChanged(object sender, RoutedEventArgs e)
    {
        if (txtSelection is null) return;
        // GetPropertyValue returns DependencyProperty.UnsetValue when the selection is mixed.
        object weight = rtb.Selection.GetPropertyValue(TextElement.FontWeightProperty);
        object size = rtb.Selection.GetPropertyValue(TextElement.FontSizeProperty);
        object family = rtb.Selection.GetPropertyValue(TextElement.FontFamilyProperty);
        string text = rtb.Selection.Text;
        txtSelection.Text = $"Selection: \"{(text.Length > 30 ? text[..30] + "..." : text)}\"\n" +
                            $"FontWeight = {Show(weight)}, FontSize = {Show(size)}\nFontFamily = {Show(family)}";
        static string Show(object v) => v == DependencyProperty.UnsetValue ? "(mixed)" : v.ToString() ?? "";
    }

    private void Rtb_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (Title is null || rtb is null) return;
        Title = $"Ex16 - RichTextBox and FlowDocument ({WholeDocument.Text.Length} chars)";
    }

    // ---------- building content in code ----------
    private void AddParagraph_Click(object sender, RoutedEventArgs e)
    {
        var p = new Paragraph();
        p.Inlines.Add(new Run($"Added at {DateTime.Now:HH:mm:ss}: ") { FontWeight = FontWeights.Bold });
        p.Inlines.Add(new Italic(new Run("a Paragraph built in code with ")));
        p.Inlines.Add(new Run("colored text") { Foreground = Brushes.Purple });
        rtb.Document.Blocks.Add(p);
        rtb.ScrollToEnd();
    }

    private void InsertButton_Click(object sender, RoutedEventArgs e)
    {
        // Insert at the caret. The caret must be inside a Paragraph for an InlineUIContainer.
        var button = new Button { Content = "Inserted", Padding = new Thickness(4, 0, 4, 0) };
        button.Click += InlineButton_Click;
        var pos = rtb.CaretPosition.GetInsertionPosition(LogicalDirection.Forward);
        if (pos.Paragraph is null)
        {
            rtb.Document.Blocks.Add(new Paragraph(new InlineUIContainer(button)));
            return;
        }
        _ = new InlineUIContainer(button, pos);
        rtb.Focus();
    }

    private void InsertTable_Click(object sender, RoutedEventArgs e)
    {
        var table = new Table { CellSpacing = 0, BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1) };
        for (int c = 0; c < 3; c++) table.Columns.Add(new TableColumn { Width = new GridLength(80) });
        var group = new TableRowGroup();
        for (int r = 0; r < 3; r++)
        {
            var row = new TableRow();
            for (int c = 0; c < 3; c++)
                row.Cells.Add(new TableCell(new Paragraph(new Run($"R{r + 1}C{c + 1}")))
                {
                    BorderBrush = Brushes.LightGray,
                    BorderThickness = new Thickness(0.5),
                    Padding = new Thickness(3),
                });
            group.Rows.Add(row);
        }
        table.RowGroups.Add(group);
        rtb.Document.Blocks.Add(table);
        rtb.ScrollToEnd();
    }

    private void InlineButton_Click(object sender, RoutedEventArgs e)
        => MessageBox.Show(this, "A WPF Button living inside the document.", "InlineUIContainer");

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        e.Handled = true;
    }

    // ---------- load / save through TextRange ----------
    private void SaveMem_Click(object sender, RoutedEventArgs e)
    {
        using var ms = new MemoryStream();
        _savedFormat = SelectedFormat;
        WholeDocument.Save(ms, _savedFormat);
        _saved = ms.ToArray();
        string preview = Encoding.UTF8.GetString(_saved);
        txtOut.Text = $"Saved {_saved.Length} bytes as {_savedFormat}:\n\n{(preview.Length > 4000 ? preview[..4000] + "\n..." : preview)}";
    }

    private void LoadMem_Click(object sender, RoutedEventArgs e)
    {
        if (_saved is null)
        {
            txtOut.Text = "Nothing saved yet - edit the document, then click 'Save to memory'.";
            return;
        }
        using var ms = new MemoryStream(_saved);
        WholeDocument.Load(ms, _savedFormat); // replaces the whole document
        txtOut.Text = $"Loaded {_saved.Length} bytes ({_savedFormat}). Note: Text format loses all formatting; Xaml/Rtf keep it (hosted controls are lost in Rtf).";
    }

    private void SaveFile_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "Rich Text (*.rtf)|*.rtf|XAML (*.xaml)|*.xaml|Text (*.txt)|*.txt", FileName = "document.rtf" };
        if (dlg.ShowDialog(this) != true) return;
        string format = FormatFromExtension(dlg.FileName);
        using var fs = File.Create(dlg.FileName);
        WholeDocument.Save(fs, format);
        txtOut.Text = $"Saved {dlg.FileName} as {format}";
    }

    private void OpenFile_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "Rich Text (*.rtf)|*.rtf|XAML (*.xaml)|*.xaml|Text (*.txt)|*.txt|All|*.*" };
        if (dlg.ShowDialog(this) != true) return;
        string format = FormatFromExtension(dlg.FileName);
        using var fs = File.OpenRead(dlg.FileName);
        try
        {
            WholeDocument.Load(fs, format);
            txtOut.Text = $"Opened {dlg.FileName} as {format}";
        }
        catch (ArgumentException ex)
        {
            txtOut.Text = $"Cannot load as {format}: {ex.Message}";
        }
    }

    private static string FormatFromExtension(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".rtf" => DataFormats.Rtf,
        ".xaml" => DataFormats.Xaml,
        _ => DataFormats.Text,
    };

    private void PlainText_Click(object sender, RoutedEventArgs e)
        => txtOut.Text = "new TextRange(doc.ContentStart, doc.ContentEnd).Text:\n\n" + WholeDocument.Text;
}
