using System.Collections.ObjectModel;
using System.Windows;

namespace Ex13_SelectorsAndHierarchical;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<ChatMessage> _chat = new();
    private readonly School _school;

    public MainWindow()
    {
        InitializeComponent();

        // ---- 1. chat ----
        var t = DateTime.Today.AddHours(9);
        _chat.Add(new ChatMessage { IsSystem = true, Text = "Li Ming joined the group", Time = t });
        _chat.Add(new ChatMessage { Sender = "Li Ming", Text = "Has everyone finished the WPF homework?", Time = t.AddMinutes(1) });
        _chat.Add(new ChatMessage { IsMine = true, Text = "Almost - templates are the last part.", Time = t.AddMinutes(2) });
        _chat.Add(new ChatMessage { Sender = "Han Mei", Text = "DataTemplateSelector is the tricky one.", Time = t.AddMinutes(3) });
        lbChat.ItemsSource = _chat;

        // ---- 2. mixed collection ----
        lbMembers.ItemsSource = new List<Member>
        {
            new Teacher { Name = "Mr. Li", Subject = "Mathematics" },
            new Pupil { Name = "Han Mei", Grade = 2 },
            new Pupil { Name = "Zhang San", Grade = 1 },
            new Teacher { Name = "Ms. Wang", Subject = "History" },
            new Pupil { Name = "Zhao Liu", Grade = 3 },
            new Pupil { Name = "Sun Qi", Grade = 2 },
        };

        // ---- 3. tree and menu ----
        _school = new School { Name = "Sunshine University" };
        var cs = new Department { Name = "Computer Science" };
        cs.Classes.Add(new ClassInfo { Name = "CS 1", StudentCount = 40 });
        cs.Classes.Add(new ClassInfo { Name = "CS 2", StudentCount = 38 });
        var art = new Department { Name = "Art" };
        art.Classes.Add(new ClassInfo { Name = "Art 1", StudentCount = 25 });
        var his = new Department { Name = "History" };
        his.Classes.Add(new ClassInfo { Name = "History 1", StudentCount = 30 });
        his.Classes.Add(new ClassInfo { Name = "History 2", StudentCount = 28 });
        _school.Departments.Add(cs);
        _school.Departments.Add(art);
        _school.Departments.Add(his);
        tvSchool.ItemsSource = new[] { _school };
        tvSchool.SelectedItemChanged += (_, e) => txtTreeSel.Text = $"SelectedItem: {e.NewValue?.GetType().Name}";

        var file = new MenuNode { Header = "_File" };
        file.Children.Add(new MenuNode { Header = "New" });
        file.Children.Add(new MenuNode { Header = "Open" });
        var recent = new MenuNode { Header = "Recent" };
        recent.Children.Add(new MenuNode { Header = "notes.txt" });
        recent.Children.Add(new MenuNode { Header = "plan.xlsx" });
        file.Children.Add(recent);
        var help = new MenuNode { Header = "_Help" };
        help.Children.Add(new MenuNode { Header = "About" });
        menu.ItemsSource = new[] { file, help };
    }

    private void Send_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtMessage.Text)) return;
        _chat.Add(new ChatMessage { IsMine = true, Text = txtMessage.Text, Time = DateTime.Now });
        txtMessage.Clear();
        lbChat.ScrollIntoView(_chat[^1]);
    }

    private void AddClass_Click(object sender, RoutedEventArgs e)
    {
        var dept = tvSchool.SelectedItem as Department ?? _school.Departments[0];
        dept.Classes.Add(new ClassInfo { Name = $"{dept.Name} {dept.Classes.Count + 1}", StudentCount = 30 });
    }
}
