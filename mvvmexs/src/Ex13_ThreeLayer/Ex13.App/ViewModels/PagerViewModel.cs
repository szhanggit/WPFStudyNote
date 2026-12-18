using Ex13.App.Infrastructure;

namespace Ex13.App.ViewModels;

/// <summary>
/// A reusable pager (the tutorial's "分页控件"): it knows nothing about students.
/// The owner calls Update(totalCount) after loading, and listens to PageChanged to reload.
/// </summary>
public class PagerViewModel : ViewModelBase
{
    private int _pageIndex = 1;
    private int _pageSize;
    private int _totalCount;
    private string _gotoPageText = "1";

    public PagerViewModel(int pageSize = 10)
    {
        _pageSize = pageSize;
        FirstCommand = new RelayCommand(_ => GoTo(1), _ => PageIndex > 1);
        PrevCommand = new RelayCommand(_ => GoTo(PageIndex - 1), _ => PageIndex > 1);
        NextCommand = new RelayCommand(_ => GoTo(PageIndex + 1), _ => PageIndex < PageCount);
        LastCommand = new RelayCommand(_ => GoTo(PageCount), _ => PageIndex < PageCount);
        GoCommand = new RelayCommand(_ => GoTo(int.Parse(GotoPageText)), _ => IsValidGotoPage());
    }

    /// <summary>Raised when the user picks another page. The owner reloads the data.</summary>
    public event EventHandler? PageChanged;

    public RelayCommand FirstCommand { get; }
    public RelayCommand PrevCommand { get; }
    public RelayCommand NextCommand { get; }
    public RelayCommand LastCommand { get; }
    public RelayCommand GoCommand { get; }

    public int PageIndex
    {
        get => _pageIndex;
        private set
        {
            if (SetProperty(ref _pageIndex, value))
            {
                GotoPageText = value.ToString();
                OnPropertyChanged(nameof(PageInfo));
                RefreshCommands();
            }
        }
    }

    public int PageSize
    {
        get => _pageSize;
        set => SetProperty(ref _pageSize, value);
    }

    public int TotalCount
    {
        get => _totalCount;
        private set => SetProperty(ref _totalCount, value);
    }

    /// <summary>At least 1, so an empty result still shows "Page 1 / 1".</summary>
    public int PageCount => Math.Max(1, (TotalCount + PageSize - 1) / PageSize);

    public string PageInfo => $"Page {PageIndex} / {PageCount}";

    public string GotoPageText
    {
        get => _gotoPageText;
        set
        {
            if (SetProperty(ref _gotoPageText, value)) GoCommand.RaiseCanExecuteChanged();
        }
    }

    /// <summary>Resets to page 1 without raising PageChanged (used when the search conditions change).</summary>
    public void Reset() => PageIndex = 1;

    /// <summary>Called by the owner after each load.</summary>
    public void Update(int totalCount)
    {
        TotalCount = totalCount;
        OnPropertyChanged(nameof(PageCount));
        OnPropertyChanged(nameof(PageInfo));

        // e.g. the last item of the last page was deleted
        if (PageIndex > PageCount)
        {
            GoTo(PageCount);
            return;
        }
        RefreshCommands();
    }

    private void GoTo(int page)
    {
        page = Math.Clamp(page, 1, PageCount);
        if (page == PageIndex) return;
        PageIndex = page;
        PageChanged?.Invoke(this, EventArgs.Empty);
    }

    private bool IsValidGotoPage()
        => int.TryParse(GotoPageText, out var p) && p >= 1 && p <= PageCount && p != PageIndex;

    private void RefreshCommands()
    {
        FirstCommand.RaiseCanExecuteChanged();
        PrevCommand.RaiseCanExecuteChanged();
        NextCommand.RaiseCanExecuteChanged();
        LastCommand.RaiseCanExecuteChanged();
        GoCommand.RaiseCanExecuteChanged();
    }
}
