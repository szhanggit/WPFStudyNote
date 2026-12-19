using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Ex04_DependencyPropertyInControls;

/// <summary>Data the window binds the custom controls to.</summary>
public class OrderLine : INotifyPropertyChanged
{
    private int _quantity = 2;
    private int _unitPrice = 15;
    private int _rating = 3;

    public string Product => "Notebook";

    public int Quantity
    {
        get => _quantity;
        set { if (Set(ref _quantity, value)) OnPropertyChanged(nameof(Total)); }
    }

    public int UnitPrice
    {
        get => _unitPrice;
        set { if (Set(ref _unitPrice, value)) OnPropertyChanged(nameof(Total)); }
    }

    public int Rating
    {
        get => _rating;
        set => Set(ref _rating, value);
    }

    public int Total => Quantity * UnitPrice;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name!);
        return true;
    }
}
