using Ex04_Collections.Models;
using Ex04_Collections.ViewModels;
using Xunit;

namespace Tests.Unit;

public class Ex04_CollectionsTests
{
    [Fact]
    public void Add_appends_a_student_and_selects_it()
    {
        var vm = new MainViewModel();
        var before = vm.Students.Count;

        vm.AddCommand.Execute(null);

        Assert.Equal(before + 1, vm.Students.Count);
        Assert.Same(vm.Students.Last(), vm.SelectedStudent);
    }

    [Fact]
    public void Remove_is_only_possible_with_a_selection()
    {
        var vm = new MainViewModel();
        Assert.False(vm.RemoveCommand.CanExecute(null));

        vm.SelectedStudent = vm.Students[0];
        Assert.True(vm.RemoveCommand.CanExecute(null));

        vm.RemoveCommand.Execute(null);
        Assert.Null(vm.SelectedStudent);
    }

    [Fact]
    public void Filter_matches_name_or_class_ignoring_case()
    {
        var vm = new MainViewModel { FilterText = "class 3" };

        Assert.True(vm.MatchesFilter(new Student { Name = "X", ClassName = "Class 3" }));
        Assert.False(vm.MatchesFilter(new Student { Name = "X", ClassName = "Class 1" }));

        vm.FilterText = "ali";
        Assert.True(vm.MatchesFilter(new Student { Name = "Alice", ClassName = "Class 1" }));
    }

    [Fact]
    public void The_collection_view_hides_items_that_do_not_match()
    {
        var vm = new MainViewModel { FilterText = "Bob" };

        var visible = vm.StudentsView.Cast<Student>().ToList();

        Assert.Single(visible);
        Assert.Equal("Bob", visible[0].Name);
    }
}
