using System.Globalization;
using System.Windows.Controls;

namespace Ex06_ConvertersValidation.Validation;

/// <summary>
/// Approach 1: a ValidationRule attached to a single Binding in XAML.
/// It checks the raw text typed by the user BEFORE it is written to the ViewModel;
/// if the rule fails, the ViewModel property is not updated at all.
/// Good for simple, reusable, format-level checks. The rule lives in the View, though,
/// so the ViewModel cannot know about the error (e.g. to disable a Save button).
/// </summary>
public class AgeRangeRule : ValidationRule
{
    public int Min { get; set; } = 0;
    public int Max { get; set; } = 150;

    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        if (!int.TryParse(value as string, NumberStyles.Integer, cultureInfo, out var age))
        {
            return new ValidationResult(false, "Please enter a whole number.");
        }

        if (age < Min || age > Max)
        {
            return new ValidationResult(false, $"Age must be between {Min} and {Max}.");
        }

        return ValidationResult.ValidResult;
    }
}
