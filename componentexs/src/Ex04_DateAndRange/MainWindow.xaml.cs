using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Ex04_DateAndRange;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        SetupDatePicker();
        Rgb_ValueChanged(this, new RoutedPropertyChangedEventArgs<double>(0, 0));
        Pbar1_ValueChanged(pbar1, new RoutedPropertyChangedEventArgs<double>(0, pbar1.Value));
    }

    // ---------- DatePicker ----------
    private void SetupDatePicker()
    {
        var today = DateTime.Today;
        var firstOfMonth = new DateTime(today.Year, today.Month, 1);
        dtTime.DisplayDateStart = firstOfMonth;                           // earliest selectable
        dtTime.DisplayDateEnd = firstOfMonth.AddMonths(2).AddDays(-1);    // latest selectable
        dtTime.DisplayDate = today;                                       // month shown when opened

        // Weekends of this month cannot be selected (except today, so "Select today" always works).
        for (var d = firstOfMonth; d.Month == today.Month; d = d.AddDays(1))
            if (d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday && d != today)
                dtTime.BlackoutDates.Add(new CalendarDateRange(d));

        dtTime.SelectedDate = today;
    }

    private void DtTime_SelectedDateChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (txtDate is null) return;
        // SelectedDate is DateTime? (null when cleared); Text is the formatted string.
        txtDate.Text = dtTime.SelectedDate is DateTime date
            ? $"SelectedDate = {date:yyyy-MM-dd}\nText         = \"{dtTime.Text}\""
            : "SelectedDate = null";
    }

    private void Today_Click(object sender, RoutedEventArgs e) => dtTime.SelectedDate = DateTime.Today;
    private void ClearDate_Click(object sender, RoutedEventArgs e) => dtTime.SelectedDate = null;
    private void OpenDrop_Click(object sender, RoutedEventArgs e) => dtTime.IsDropDownOpen = true;

    // ---------- Calendar ----------
    private void SelCalendar_SelectedDatesChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (selCalendar.SelectedDates.Count == 0)
        {
            txtStart.Text = txtEnd.Text = "";
            txtCount.Text = "No date selected";
            return;
        }
        // The tutorial's code: first and last selected date as a time range.
        var dates = selCalendar.SelectedDates.OrderBy(d => d).ToList();
        txtStart.Text = dates.First().ToString("yyyy-MM-dd 00:00:00");
        txtEnd.Text = dates.Last().ToString("yyyy-MM-dd 23:59:59");
        txtCount.Text = $"{dates.Count} day(s) selected";
    }

    private void Mode_Checked(object sender, RoutedEventArgs e)
    {
        // XAML sets attributes in order: IsChecked="True" fires Checked BEFORE Tag is set, so Tag can still be null here.
        if (selCalendar is null || ((RadioButton)sender).Tag is not string mode) return;
        selCalendar.DisplayMode = Enum.Parse<CalendarMode>(mode);
    }

    private void CboSelMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (selCalendar is null) return;
        selCalendar.SelectedDates.Clear();
        selCalendar.SelectionMode = Enum.Parse<CalendarSelectionMode>((string)((ComboBoxItem)cboSelMode.SelectedItem).Content);
    }

    // ---------- Slider ----------
    private void Rgb_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (colorBox is null || sG is null || sB is null) return; // ValueChanged fires while the sliders are being created
        var c = Color.FromRgb((byte)sR.Value, (byte)sG.Value, (byte)sB.Value);
        colorBox.Background = new SolidColorBrush(c);
        txtColor.Text = $"#{c.R:X2}{c.G:X2}{c.B:X2}";
    }

    // ---------- ProgressBar ----------
    private void Pbar1_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (pbar2 is null) return;
        pbar2.Value = e.NewValue;
        txtPbar.Text = $"ValueChanged: {e.OldValue:0} -> {e.NewValue:0}  ({e.NewValue / pbar1.Maximum:P0})";
    }

    private void ChkIndeterminate_Changed(object sender, RoutedEventArgs e)
        => pbar1.IsIndeterminate = pbar2.IsIndeterminate = chkIndeterminate.IsChecked == true;
}
