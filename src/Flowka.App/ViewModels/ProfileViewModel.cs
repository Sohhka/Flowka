using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Flowka.App.Extensions;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.ViewModels;

/// <summary>
/// Represents a connected account provider.
/// </summary>
public class ConnectedAccount : ObservableObject
{
    private bool _isConnected;

    public string ProviderId { get; }
    public string ProviderName { get; }
    public string Icon { get; }
    public string IconFontFamily { get; }
    public string IconColor { get; }
    public string Description { get; }

    public bool IsConnected
    {
        get => _isConnected;
        set => SetProperty(ref _isConnected, value);
    }

    public ConnectedAccount(string providerId, string providerName, string icon, string iconFontFamily, string iconColor, string description, bool isConnected = false)
    {
        ProviderId = providerId;
        ProviderName = providerName;
        Icon = icon;
        IconFontFamily = iconFontFamily;
        IconColor = iconColor;
        Description = description;
        IsConnected = isConnected;
    }
}

public partial class ProfileViewModel : BaseViewModel
{
    private readonly ISettingsService _settingsService;
    private readonly IImageService _imageService;

    [ObservableProperty]
    private string _userName = string.Empty;

    [ObservableProperty]
    private string _userEmail = string.Empty;

    [ObservableProperty]
    private string? _avatarPath;

    [ObservableProperty]
    private string _userInitials = "U";

    [ObservableProperty]
    private List<ConnectedAccount> _connectedAccounts = new();

    public ProfileViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        ISettingsService settingsService,
        IImageService imageService)
        : base(navigationService, dialogService)
    {
        _settingsService = settingsService;
        _imageService = imageService;
        Title = Localize.Get("Profile_Title");

        InitializeConnectedAccounts();
    }

    private void InitializeConnectedAccounts()
    {
        ConnectedAccounts = new List<ConnectedAccount>
        {
            new("google", "Google", "\uf1a0", "FABrands", "#4285F4", Localize.Get("Profile_Google_Description"), IsProviderConnected("google")),
            new("github", "GitHub", "\uf09b", "FABrands", "#333333", Localize.Get("Profile_GitHub_Description"), IsProviderConnected("github")),
            new("spotify", "Spotify", "\uf1bc", "FABrands", "#1DB954", Localize.Get("Profile_Spotify_Description"), IsProviderConnected("spotify")),
        };
    }

    private bool IsProviderConnected(string providerId)
    {
        return _settingsService.Get($"connected_{providerId}", false);
    }

    public override Task InitializeAsync()
    {
        LoadProfile();
        return Task.CompletedTask;
    }

    private void LoadProfile()
    {
        UserName = _settingsService.Get("user_name", Localize.Get("Profile_DefaultName"));
        UserEmail = _settingsService.Get("user_email", "");
        AvatarPath = _settingsService.Get<string?>("user_avatar", null);

        UpdateInitials();
    }

    private void UpdateInitials()
    {
        if (string.IsNullOrWhiteSpace(UserName))
        {
            UserInitials = "U";
            return;
        }

        var parts = UserName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2)
        {
            UserInitials = $"{parts[0][0]}{parts[1][0]}".ToUpperInvariant();
        }
        else if (parts.Length == 1 && parts[0].Length >= 2)
        {
            UserInitials = parts[0].Substring(0, 2).ToUpperInvariant();
        }
        else
        {
            UserInitials = "U";
        }
    }

    [RelayCommand]
    private async Task ChangeAvatarAsync()
    {
        try
        {
            var imageAttachment = await _imageService.PickAndSaveImageAsync();
            if (imageAttachment == null || string.IsNullOrEmpty(imageAttachment.FilePath))
                return;

            // Update on main thread to avoid UI issues
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                AvatarPath = imageAttachment.FilePath;
                await _settingsService.SetAsync("user_avatar", imageAttachment.FilePath);
            });

            // Refresh sidebar profile picture
            RefreshShellProfilePicture();

            await DialogService.ShowToastAsync(Localize.Get("Profile_AvatarUpdated"));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Change avatar error: {ex.Message}");
            await DialogService.ShowAlertAsync(Localize.Get("Error"), Localize.Get("Profile_AvatarError"));
        }
    }

    [RelayCommand]
    private async Task EditNameAsync()
    {
        var newName = await DialogService.ShowPromptAsync(
            Localize.Get("Profile_EditName"),
            Localize.Get("Profile_NamePlaceholder"),
            initialValue: UserName);

        if (string.IsNullOrWhiteSpace(newName))
            return;

        UserName = newName;
        UpdateInitials();
        await _settingsService.SetAsync("user_name", newName);

        // Refresh sidebar name
        RefreshShellProfilePicture();
    }

    [RelayCommand]
    private async Task EditEmailAsync()
    {
        var newEmail = await DialogService.ShowPromptAsync(
            Localize.Get("Profile_EditEmail"),
            Localize.Get("Profile_EmailPlaceholder"),
            initialValue: UserEmail);

        if (string.IsNullOrWhiteSpace(newEmail))
            return;

        UserEmail = newEmail;
        await _settingsService.SetAsync("user_email", newEmail);
    }

    [RelayCommand]
    private async Task ToggleConnectionAsync(ConnectedAccount account)
    {
        if (account == null) return;

        try
        {
            if (account.IsConnected)
            {
                // Disconnect
                var confirm = await DialogService.ShowConfirmationAsync(
                    Localize.Get("Profile_Disconnect"),
                    Localize.Get("Profile_DisconnectConfirm", account.ProviderName));

                if (!confirm)
                    return;

                account.IsConnected = false;
                await _settingsService.SetAsync($"connected_{account.ProviderId}", false);
                await _settingsService.SetAsync($"connected_{account.ProviderId}_email", "");
                await DialogService.ShowToastAsync(Localize.Get("Profile_Disconnected", account.ProviderName));
            }
            else
            {
                // Connect account
                var email = await DialogService.ShowPromptAsync(
                    Localize.Get("Profile_Connect", account.ProviderName),
                    Localize.Get("Profile_ConnectPrompt", account.ProviderName),
                    initialValue: UserEmail);

                if (string.IsNullOrWhiteSpace(email))
                    return;

                account.IsConnected = true;
                await _settingsService.SetAsync($"connected_{account.ProviderId}", true);
                await _settingsService.SetAsync($"connected_{account.ProviderId}_email", email);
                await DialogService.ShowToastAsync(Localize.Get("Profile_Connected", account.ProviderName));
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Toggle connection error: {ex.Message}");
            await DialogService.ShowAlertAsync(
                Localize.Get("Error"),
                Localize.Get("Profile_ConnectionError", account.ProviderName));
        }
    }

    [RelayCommand]
    private async Task RemoveAvatarAsync()
    {
        if (string.IsNullOrEmpty(AvatarPath))
            return;

        var confirm = await DialogService.ShowConfirmationAsync(
            Localize.Get("Profile_RemoveAvatar"),
            Localize.Get("Profile_RemoveAvatarConfirm"));

        if (!confirm)
            return;

        AvatarPath = null;
        await _settingsService.SetAsync<string?>("user_avatar", null);

        // Refresh sidebar to show logo
        RefreshShellProfilePicture();

        await DialogService.ShowToastAsync(Localize.Get("Profile_AvatarRemoved"));
    }

    private static void RefreshShellProfilePicture()
    {
        try
        {
            if (Application.Current?.MainPage is AppShell appShell)
            {
                appShell.LoadProfilePicture();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error refreshing shell profile: {ex.Message}");
        }
    }
}
