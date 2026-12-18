using System.IO;
using Ex12_DialogService.Services;
using Ex12_DialogService.ViewModels;
using Xunit;

namespace Tests.Unit;

public class Ex12_DialogServiceTests
{
    /// <summary>
    /// The whole point of IDialogService: tests answer dialogs with prepared values, no window appears.
    /// </summary>
    private sealed class FakeDialogService : IDialogService
    {
        public bool ConfirmAnswer { get; set; }
        public Func<IDialogViewModel, bool?> DialogHandler { get; set; } = _ => false;
        public List<string> Messages { get; } = new();
        public string? FileToOpen { get; set; }

        public void ShowMessage(string message, string title = "Information") => Messages.Add(message);
        public bool Confirm(string message, string title = "Please confirm") => ConfirmAnswer;
        public bool? ShowDialog(IDialogViewModel viewModel) => DialogHandler(viewModel);
        public string? OpenFile(string filter) => FileToOpen;
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 2)]
    public void Delete_depends_on_the_users_answer(bool answer, int expectedCount)
    {
        var dialogs = new FakeDialogService { ConfirmAnswer = answer };
        var vm = new MainViewModel(dialogs);
        vm.SelectedContact = vm.Contacts[0];

        vm.DeleteCommand.Execute(null);

        Assert.Equal(expectedCount, vm.Contacts.Count);
    }

    [Fact]
    public void Add_uses_the_values_entered_in_the_dialog()
    {
        var dialogs = new FakeDialogService
        {
            // Simulate the user typing into the dialog and clicking OK.
            DialogHandler = dialogVm =>
            {
                var edit = (EditContactViewModel)dialogVm;
                edit.Name = "Carol";
                edit.Phone = "13900000000";
                return true;
            }
        };
        var vm = new MainViewModel(dialogs);

        vm.AddCommand.Execute(null);

        Assert.Equal(3, vm.Contacts.Count);
        Assert.Equal("Carol", vm.SelectedContact!.Name);
    }

    [Fact]
    public void Cancelling_the_edit_dialog_changes_nothing()
    {
        var dialogs = new FakeDialogService
        {
            DialogHandler = dialogVm =>
            {
                ((EditContactViewModel)dialogVm).Name = "Changed";
                return false;
            }
        };
        var vm = new MainViewModel(dialogs);
        vm.SelectedContact = vm.Contacts[0];

        vm.EditCommand.Execute(null);

        Assert.Equal("Alice", vm.Contacts[0].Name);
    }

    [Fact]
    public void Import_reads_the_chosen_file_and_reports_the_count()
    {
        var file = Path.GetTempFileName();
        File.WriteAllLines(file, new[] { "Dan,1,dan@example.com", "Eve,2,eve@example.com" });
        try
        {
            var dialogs = new FakeDialogService { FileToOpen = file };
            var vm = new MainViewModel(dialogs);

            vm.ImportCommand.Execute(null);

            Assert.Equal(4, vm.Contacts.Count);
            Assert.Equal("Imported 2 contact(s).", dialogs.Messages.Single());
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void EditContact_OK_requires_a_name_and_raises_CloseRequested_true()
    {
        var vm = new EditContactViewModel();
        bool? result = null;
        vm.CloseRequested += (_, r) => result = r;

        Assert.False(vm.OkCommand.CanExecute(null));
        vm.Name = "Frank";
        vm.OkCommand.Execute(null);

        Assert.True(result);
    }
}
