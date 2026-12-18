using System.Collections.ObjectModel;
using Ex07_WindowManager.Models;
using Ex07_WindowManager.Services;

namespace Ex07_WindowManager.ViewModels;

public class MainViewModel : ViewModelBase
{
    /// <summary>Window keys, shared by the View (which registers them) and the ViewModel (which opens them).</summary>
    public const string DetailWindowKey = "DetailWindow";
    public const string AboutWindowKey = "AboutWindow";

    private Product? _selectedProduct;
    private string _log = "";

    public MainViewModel()
    {
        Products = new ObservableCollection<Product>
        {
            new() { Id = 1, Name = "Keyboard", Price = 199 },
            new() { Id = 2, Name = "Mouse", Price = 89 },
            new() { Id = 3, Name = "Monitor", Price = 1299 },
        };

        OpenDetailCommand = new RelayCommand(_ => OpenDetail(isDialog: false), _ => SelectedProduct != null);
        OpenDetailDialogCommand = new RelayCommand(_ => OpenDetail(isDialog: true), _ => SelectedProduct != null);
        OpenAboutCommand = new RelayCommand(_ => WindowManager.ShowWindow(AboutWindowKey, null, isDialog: true));
    }

    public ObservableCollection<Product> Products { get; }

    public RelayCommand OpenDetailCommand { get; }
    public RelayCommand OpenDetailDialogCommand { get; }
    public RelayCommand OpenAboutCommand { get; }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (SetProperty(ref _selectedProduct, value))
            {
                OpenDetailCommand.RaiseCanExecuteChanged();
                OpenDetailDialogCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string Log
    {
        get => _log;
        private set => SetProperty(ref _log, value);
    }

    private void OpenDetail(bool isDialog)
    {
        if (SelectedProduct is null) return;

        // The ViewModel creates the next ViewModel and asks the WindowManager to show it.
        // It never references DetailWindow (a View type) directly.
        var detailVm = new DetailViewModel(SelectedProduct, saved =>
            Log += $"{DateTime.Now:HH:mm:ss}  Saved {saved.Name} ({saved.Price:0.00}){Environment.NewLine}");

        WindowManager.ShowWindow(DetailWindowKey, detailVm, isDialog);

        // For a modal window this line runs only after the dialog is closed.
        Log += isDialog
            ? $"{DateTime.Now:HH:mm:ss}  Modal dialog closed{Environment.NewLine}"
            : $"{DateTime.Now:HH:mm:ss}  Modeless window opened (code continues immediately){Environment.NewLine}";
    }
}
