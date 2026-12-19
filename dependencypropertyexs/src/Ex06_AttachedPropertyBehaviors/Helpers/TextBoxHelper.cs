using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace Ex06_AttachedPropertyBehaviors.Helpers;

/// <summary>
/// Two behaviors for TextBox, each switched on by an attached property.
/// The pattern is always the same: in the property changed callback, subscribe to (or
/// unsubscribe from) the element's events. That is all a "behavior" is.
/// </summary>
public static class TextBoxHelper
{
    // ---- SelectAllOnFocus ---------------------------------------------------------------

    public static readonly DependencyProperty SelectAllOnFocusProperty = DependencyProperty.RegisterAttached(
        "SelectAllOnFocus", typeof(bool), typeof(TextBoxHelper), new PropertyMetadata(false, OnSelectAllOnFocusChanged));

    public static bool GetSelectAllOnFocus(DependencyObject d) => (bool)d.GetValue(SelectAllOnFocusProperty);
    public static void SetSelectAllOnFocus(DependencyObject d, bool value) => d.SetValue(SelectAllOnFocusProperty, value);

    private static void OnSelectAllOnFocusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not TextBox tb) return;
        tb.GotKeyboardFocus -= Tb_GotKeyboardFocus;
        tb.PreviewMouseLeftButtonDown -= Tb_PreviewMouseLeftButtonDown;
        if ((bool)e.NewValue)
        {
            tb.GotKeyboardFocus += Tb_GotKeyboardFocus;
            tb.PreviewMouseLeftButtonDown += Tb_PreviewMouseLeftButtonDown;
        }
    }

    private static void Tb_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) => ((TextBox)sender).SelectAll();

    private static void Tb_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        // Without this, the mouse click that gives focus would immediately place the caret
        // and undo the SelectAll.
        var tb = (TextBox)sender;
        if (!tb.IsKeyboardFocusWithin)
        {
            tb.Focus();
            e.Handled = true;
        }
    }

    // ---- Placeholder (watermark) --------------------------------------------------------

    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.RegisterAttached(
        "Placeholder", typeof(string), typeof(TextBoxHelper), new PropertyMetadata(null, OnPlaceholderChanged));

    public static string? GetPlaceholder(DependencyObject d) => (string?)d.GetValue(PlaceholderProperty);
    public static void SetPlaceholder(DependencyObject d, string? value) => d.SetValue(PlaceholderProperty, value);

    private static void OnPlaceholderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not TextBox tb) return;
        tb.Loaded -= Tb_Refresh;
        tb.TextChanged -= Tb_Refresh;
        tb.Loaded += Tb_Refresh;       // the adorner layer exists only after Loaded
        tb.TextChanged += Tb_Refresh;
        if (tb.IsLoaded) Refresh(tb);
    }

    private static void Tb_Refresh(object sender, RoutedEventArgs e) => Refresh((TextBox)sender);

    private static void Refresh(TextBox tb)
    {
        var layer = AdornerLayer.GetAdornerLayer(tb);
        if (layer is null) return;

        var existing = layer.GetAdorners(tb)?.OfType<PlaceholderAdorner>().FirstOrDefault();
        bool show = string.IsNullOrEmpty(tb.Text) && !string.IsNullOrEmpty(GetPlaceholder(tb));

        if (show && existing is null) layer.Add(new PlaceholderAdorner(tb));
        else if (!show && existing is not null) layer.Remove(existing);
    }

    /// <summary>Draws the placeholder text on top of an empty TextBox.</summary>
    private sealed class PlaceholderAdorner : Adorner
    {
        public PlaceholderAdorner(TextBox adorned) : base(adorned)
        {
            IsHitTestVisible = false; // clicks go through to the TextBox
        }

        protected override void OnRender(DrawingContext dc)
        {
            var tb = (TextBox)AdornedElement;
            var text = new FormattedText(GetPlaceholder(tb) ?? "", CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                new Typeface(tb.FontFamily, FontStyles.Italic, FontWeights.Normal, FontStretches.Normal),
                tb.FontSize, Brushes.Gray, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            dc.DrawText(text, new Point(tb.Padding.Left + 4, (tb.ActualHeight - text.Height) / 2));
        }
    }
}
