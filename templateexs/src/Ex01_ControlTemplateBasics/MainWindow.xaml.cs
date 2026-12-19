using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Xml;

namespace Ex01_ControlTemplateBasics;

public partial class MainWindow : Window
{
    private int _clicks;

    public MainWindow()
    {
        InitializeComponent();
        ShowTemplate("Button");
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        txtClicks.Text = $"Clicks: {++_clicks} (last: {((Button)sender).Content})";
    }

    private void CboType_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // SelectionChanged fires during InitializeComponent (IsSelected="True"), before txtTemplate exists.
        if (txtTemplate is null || cboType.SelectedItem is not ComboBoxItem item) return;
        ShowTemplate((string)item.Content);
    }

    private void ShowTemplate(string typeName)
    {
        // Create a control, apply its default style, then serialize its Template.
        var type = typeof(Control).Assembly.GetType("System.Windows.Controls." + typeName)!;
        var control = (Control)Activator.CreateInstance(type)!;
        control.ApplyTemplate();
        var template = control.Template;
        if (template is null) { txtTemplate.Text = "(no template)"; return; }

        var sb = new StringBuilder();
        using (var writer = XmlWriter.Create(sb, new XmlWriterSettings { Indent = true, OmitXmlDeclaration = true }))
            XamlWriter.Save(template, writer);
        txtTemplate.Text = sb.ToString();
    }
}
