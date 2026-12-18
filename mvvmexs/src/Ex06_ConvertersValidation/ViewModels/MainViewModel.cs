namespace Ex06_ConvertersValidation.ViewModels;

/// <summary>Holds the converter demo values and the two validation ViewModels.</summary>
public class MainViewModel : ViewModelBase
{
    private bool _showDetails = true;
    private int _age = 16;
    private string _firstName = "Lily";
    private string _lastName = "Wang";
    private double _celsius = 25;
    private int _ruleAge = 30;
    private decimal _price = 1234.5m;
    private DateTime _birthday = new(2001, 5, 20);

    // ---- Converter demo ----
    public bool ShowDetails { get => _showDetails; set => SetProperty(ref _showDetails, value); }
    public int Age { get => _age; set => SetProperty(ref _age, value); }
    public string FirstName { get => _firstName; set => SetProperty(ref _firstName, value); }
    public string LastName { get => _lastName; set => SetProperty(ref _lastName, value); }
    public double Celsius { get => _celsius; set => SetProperty(ref _celsius, value); }
    public decimal Price { get => _price; set => SetProperty(ref _price, value); }
    public DateTime Birthday { get => _birthday; set => SetProperty(ref _birthday, value); }

    // ---- Validation demos ----

    /// <summary>Validated by AgeRangeRule in XAML; invalid text never reaches this property.</summary>
    public int RuleAge { get => _ruleAge; set => SetProperty(ref _ruleAge, value); }

    public DataErrorInfoViewModel DataErrorInfoForm { get; } = new();
    public RegisterViewModel RegisterForm { get; } = new();
}
