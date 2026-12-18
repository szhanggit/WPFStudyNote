using Ex10_DependencyInjection.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Ex10_DependencyInjection;

/// <summary>
/// The ViewModelLocator pattern: an object in App.xaml resources whose properties return ViewModels
/// from the container. A View can then write
///   DataContext="{Binding ClockViewModel, Source={StaticResource Locator}}"
/// which is useful for UserControls that are created by XAML (not by the container).
///
/// It is a "service locator", so use it only at the View boundary; constructor injection is preferred.
/// </summary>
public class ViewModelLocator
{
    public ClockViewModel? ClockViewModel => App.Services?.GetRequiredService<ClockViewModel>();
}
