using System.Globalization;
using System.Windows;
using Ex06_ConvertersValidation.Converters;
using Ex06_ConvertersValidation.Validation;
using Ex06_ConvertersValidation.ViewModels;
using Xunit;

namespace Tests.Unit;

public class Ex06_ConvertersValidationTests
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    [Fact]
    public void BoolToVisibility_supports_Invert()
    {
        var normal = new BoolToVisibilityConverter();
        var inverted = new BoolToVisibilityConverter { Invert = true };

        Assert.Equal(Visibility.Visible, normal.Convert(true, typeof(Visibility), null, Culture));
        Assert.Equal(Visibility.Collapsed, inverted.Convert(true, typeof(Visibility), null, Culture));
    }

    [Fact]
    public void CelsiusToFahrenheit_converts_both_ways()
    {
        var converter = new CelsiusToFahrenheitConverter();

        Assert.Equal("212", converter.Convert(100.0, typeof(string), null, Culture));
        Assert.Equal(100.0, converter.ConvertBack("212", typeof(double), null, Culture));
        Assert.Equal(DependencyProperty.UnsetValue, converter.ConvertBack("abc", typeof(double), null, Culture));
    }

    [Fact]
    public void FullNameMultiConverter_joins_non_empty_parts()
    {
        var converter = new FullNameMultiConverter();

        Assert.Equal("Lily Wang", converter.Convert(new object[] { "Lily", "Wang" }, typeof(string), null, Culture));
        Assert.Equal("(no name)", converter.Convert(new object[] { "", " " }, typeof(string), null, Culture));
    }

    [Theory]
    [InlineData("30", true)]
    [InlineData("0", false)]
    [InlineData("200", false)]
    [InlineData("abc", false)]
    public void AgeRangeRule_checks_number_and_range(string input, bool expectedValid)
    {
        var rule = new AgeRangeRule { Min = 1, Max = 120 };

        Assert.Equal(expectedValid, rule.Validate(input, Culture).IsValid);
    }

    [Fact]
    public void IDataErrorInfo_indexer_reports_errors_per_property()
    {
        var vm = new DataErrorInfoViewModel { UserName = "ab", Email = "no-at-sign" };

        Assert.NotEmpty(vm[nameof(vm.UserName)]);
        Assert.NotEmpty(vm[nameof(vm.Email)]);

        vm.UserName = "alice";
        vm.Email = "alice@example.com";
        Assert.Empty(vm[nameof(vm.UserName)]);
        Assert.Empty(vm[nameof(vm.Email)]);
    }

    [Fact]
    public void INotifyDataErrorInfo_can_hold_several_errors_for_one_property()
    {
        var vm = new RegisterViewModel { Password = "abc" }; // too short AND no digit

        var errors = vm.GetErrors(nameof(vm.Password)).Cast<string>().ToList();

        Assert.Equal(2, errors.Count);
        Assert.True(vm.HasErrors);
    }

    [Fact]
    public void Changing_Password_revalidates_ConfirmPassword()
    {
        var vm = new RegisterViewModel { UserName = "alice", Password = "secret1", ConfirmPassword = "secret1" };
        Assert.Empty(vm.GetErrors(nameof(vm.ConfirmPassword)).Cast<string>());

        vm.Password = "secret2";

        Assert.Single(vm.GetErrors(nameof(vm.ConfirmPassword)).Cast<string>());
    }

    [Fact]
    public void Submit_is_enabled_only_for_a_valid_complete_form()
    {
        var vm = new RegisterViewModel();
        Assert.False(vm.SubmitCommand.CanExecute(null));

        vm.UserName = "alice";
        vm.Password = "secret1";
        vm.ConfirmPassword = "secret1";

        Assert.True(vm.SubmitCommand.CanExecute(null));
    }
}
