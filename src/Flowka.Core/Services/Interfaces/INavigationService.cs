namespace Flowka.Core.Services.Interfaces;

/// <summary>
/// Service de navigation entre les pages
/// </summary>
public interface INavigationService
{
    Task NavigateToAsync(string route);
    Task NavigateToAsync(string route, IDictionary<string, object> parameters);
    Task GoBackAsync();
    Task GoToRootAsync();
    bool CanGoBack { get; }
}

/// <summary>
/// Service de dialogue et de notifications
/// </summary>
public interface IDialogService
{
    Task<bool> ShowConfirmationAsync(string title, string message, string acceptButton = "Oui", string cancelButton = "Non");
    Task ShowAlertAsync(string title, string message, string buttonText = "OK");
    Task<string?> ShowPromptAsync(string title, string message, string placeholder = "", string? initialValue = null);
    Task ShowToastAsync(string message, int durationMs = 3000);
    Task<T?> ShowActionSheetAsync<T>(string title, IEnumerable<T> options, Func<T, string> displaySelector, string? cancel = "Annuler");
}

/// <summary>
/// Service de gestion des paramètres utilisateur
/// </summary>
public interface ISettingsService
{
    T? Get<T>(string key, T? defaultValue = default);
    Task SetAsync<T>(string key, T value);
    Task<bool> ContainsKeyAsync(string key);
    Task RemoveAsync(string key);
    Task ClearAsync();
}
