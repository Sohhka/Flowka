using Flowka.Core.Services.Interfaces;

namespace Flowka.App.Services;

/// <summary>
/// Service de navigation pour .NET MAUI
/// </summary>
public class NavigationService : INavigationService
{
    public bool CanGoBack => Shell.Current?.Navigation?.NavigationStack?.Count > 1;

    public async Task NavigateToAsync(string route)
    {
        await Shell.Current.GoToAsync(route);
    }

    public async Task NavigateToAsync(string route, IDictionary<string, object> parameters)
    {
        await Shell.Current.GoToAsync(route, parameters);
    }

    public async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    public async Task GoToRootAsync()
    {
        await Shell.Current.GoToAsync("//dashboard");
    }
}
