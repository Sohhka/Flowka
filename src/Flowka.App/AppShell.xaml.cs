using CommunityToolkit.Maui.Views;
using Flowka.App.Extensions;
using Flowka.App.Views.Pages;
using Flowka.App.Views.Popups;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App;

public partial class AppShell : Shell
{
    // Social media URLs
    private const string WebsiteUrl = "https://github.com/Sohhka";
    private const string InstagramUrl = "https://www.instagram.com/sohhka_/";
    private const string TwitterUrl = "https://x.com/sohhka";
    private const string DiscordUrl = "https://discord.gg/PPrKRwpc8u";

    public AppShell()
    {
        InitializeComponent();

        // Set localized titles for flyout items
        DashboardItem.Title = Localize.Get("Nav_Dashboard");
        KanbanItem.Title = Localize.Get("Nav_Kanban");
        CalendarItem.Title = Localize.Get("Nav_Calendar");
        NotesItem.Title = Localize.Get("Nav_Notes");
        ProfileItem.Title = Localize.Get("Nav_Profile");
        SettingsItem.Title = Localize.Get("Nav_Settings");

        // Enregistrement des routes pour la navigation
        RegisterRoutes();

        // Load profile picture when shell appears
        Loaded += OnShellLoaded;
    }

    private void OnShellLoaded(object? sender, EventArgs e)
    {
        LoadProfilePicture();
    }

    /// <summary>
    /// Loads and displays the user's profile picture in the flyout header.
    /// Call this method to refresh the profile picture after changes.
    /// </summary>
    public void LoadProfilePicture()
    {
        try
        {
            var settingsService = Application.Current?.Handler?.MauiContext?.Services.GetService<ISettingsService>();
            if (settingsService == null)
                return;

            var avatarPath = settingsService.Get<string?>("user_avatar", null);
            var userName = settingsService.Get("user_name", "Flowka");

            MainThread.BeginInvokeOnMainThread(() =>
            {
                // Update user name
                if (UserNameLabel != null)
                {
                    UserNameLabel.Text = userName;
                }

                // Update profile picture
                if (!string.IsNullOrEmpty(avatarPath) && File.Exists(avatarPath))
                {
                    if (ProfilePictureImage != null)
                    {
                        ProfilePictureImage.Source = ImageSource.FromFile(avatarPath);
                    }
                    if (ProfilePictureFrame != null)
                    {
                        ProfilePictureFrame.IsVisible = true;
                    }
                    if (LogoFrame != null)
                    {
                        LogoFrame.IsVisible = false;
                    }
                }
                else
                {
                    // Show default logo
                    if (ProfilePictureFrame != null)
                    {
                        ProfilePictureFrame.IsVisible = false;
                    }
                    if (LogoFrame != null)
                    {
                        LogoFrame.IsVisible = true;
                    }
                }
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading profile picture: {ex.Message}");
        }
    }

    private static void RegisterRoutes()
    {
        // Routes pour l'authentification
        Routing.RegisterRoute("auth", typeof(AuthPage));
        Routing.RegisterRoute("login", typeof(LoginPage));
        Routing.RegisterRoute("register", typeof(RegisterPage));

        // Routes pour les détails
        Routing.RegisterRoute("task/detail", typeof(TaskDetailPage));
        Routing.RegisterRoute("task/new", typeof(TaskDetailPage));
        Routing.RegisterRoute("note/detail", typeof(NoteDetailPage));
        Routing.RegisterRoute("note/new", typeof(NoteDetailPage));
        Routing.RegisterRoute("project/detail", typeof(ProjectDetailPage));
        Routing.RegisterRoute("calendar/event", typeof(EventDetailPage));
        Routing.RegisterRoute("event/detail", typeof(EventDetailPage));
    }

    #region Logout Handler

    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        var popup = new FlowkaAlertPopup(
            Localize.Get("Auth_Logout"),
            Localize.Get("Settings_LogoutConfirm"),
            Localize.Get("Yes"),
            Localize.Get("No"));
        var result = await this.ShowPopupAsync(popup);

        if (result is not true)
            return;

        try
        {
            // Clear auth state via service
            var authService = Application.Current?.Handler?.MauiContext?.Services.GetService<IAuthService>();
            if (authService != null)
            {
                await authService.LogoutAsync();
            }

            // Clear secure storage
            SecureStorage.Remove("flowka_user_email");
            SecureStorage.Remove("flowka_user_token");

            // Return to auth page (same pattern as App.OnStart for unauthenticated users)
            if (Application.Current != null)
            {
                var authPage = Application.Current.Handler?.MauiContext?.Services
                    .GetRequiredService<AuthPage>();
                Application.Current.MainPage = authPage;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Logout error: {ex.Message}");
        }
    }

    #endregion

    #region Social Media Click Handlers

    private async void OnWebsiteClicked(object? sender, EventArgs e)
    {
        await OpenUrlAsync(WebsiteUrl);
    }

    private async void OnInstagramClicked(object? sender, EventArgs e)
    {
        await OpenUrlAsync(InstagramUrl);
    }

    private async void OnTwitterClicked(object? sender, EventArgs e)
    {
        await OpenUrlAsync(TwitterUrl);
    }

    private async void OnDiscordClicked(object? sender, EventArgs e)
    {
        await OpenUrlAsync(DiscordUrl);
    }

    private static async Task OpenUrlAsync(string url)
    {
        try
        {
            await Browser.Default.OpenAsync(url, BrowserLaunchMode.External);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error opening URL: {ex.Message}");
        }
    }

    #endregion
}
