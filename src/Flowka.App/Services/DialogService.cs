using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;
using Flowka.App.Extensions;
using Flowka.App.Views.Popups;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.Services;

/// <summary>
/// Service de dialogues et notifications avec popups Flowka personnalises
/// </summary>
public class DialogService : IDialogService
{
    private Page CurrentPage => Application.Current?.MainPage
        ?? throw new InvalidOperationException("No main page available");

    public async Task<bool> ShowConfirmationAsync(string title, string message, string? acceptButton = null, string? cancelButton = null)
    {
        acceptButton ??= Localize.Get("Yes");
        cancelButton ??= Localize.Get("No");
        var popup = new FlowkaAlertPopup(title, message, acceptButton, cancelButton);
        var result = await CurrentPage.ShowPopupAsync(popup);
        return result is true;
    }

    public async Task ShowAlertAsync(string title, string message, string? buttonText = null)
    {
        buttonText ??= Localize.Get("Ok");
        var popup = new FlowkaAlertPopup(title, message, buttonText);
        await CurrentPage.ShowPopupAsync(popup);
    }

    public async Task<string?> ShowPromptAsync(string title, string message, string placeholder = "", string? initialValue = null)
    {
        var popup = new FlowkaPromptPopup(title, message, placeholder, initialValue);
        var result = await CurrentPage.ShowPopupAsync(popup);
        return result as string;
    }

    public async Task ShowToastAsync(string message, int durationMs = 3000)
    {
        var duration = durationMs <= 2000 ? ToastDuration.Short : ToastDuration.Long;
        var toast = Toast.Make(message, duration);
        await toast.Show();
    }

    public async Task<T?> ShowActionSheetAsync<T>(string title, IEnumerable<T> options, Func<T, string> displaySelector, string? cancel = null)
    {
        cancel ??= Localize.Get("Cancel");
        var optionsList = options.ToList();
        var displayOptions = optionsList.Select(displaySelector).ToArray();

        var popup = new FlowkaActionSheetPopup(title, displayOptions, cancel);
        var result = await CurrentPage.ShowPopupAsync(popup);

        if (result is string selected)
        {
            var index = Array.IndexOf(displayOptions, selected);
            return index >= 0 ? optionsList[index] : default;
        }

        return default;
    }
}
