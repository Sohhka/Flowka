using Flowka.Core.Services.Interfaces;

namespace Flowka.App.Services;

/// <summary>
/// Service Spotify - Utilise l'API Web Spotify pour le contrôle de lecture.
/// Nécessite un compte Spotify Premium et des credentials d'API.
/// </summary>
public class SpotifyService : ISpotifyService
{
    private readonly ISettingsService _settingsService;
    private bool _isConnected;

    public bool IsConnected => _isConnected;

    public SpotifyService(ISettingsService settingsService)
    {
        _settingsService = settingsService;
        _isConnected = _settingsService.Get("connected_spotify", false);
    }

    public Task<bool> ConnectAsync()
    {
        _isConnected = _settingsService.Get("connected_spotify", false);
        return Task.FromResult(_isConnected);
    }

    public Task DisconnectAsync()
    {
        _isConnected = false;
        return Task.CompletedTask;
    }

    public Task<SpotifyTrackInfo?> GetCurrentTrackAsync()
    {
        if (!_isConnected)
            return Task.FromResult<SpotifyTrackInfo?>(null);

        // Placeholder - sera remplacé par l'appel API Spotify réel
        return Task.FromResult<SpotifyTrackInfo?>(null);
    }

    public Task PlayAsync() => OpenSpotifySafeAsync();
    public Task PauseAsync() => OpenSpotifySafeAsync();
    public Task NextTrackAsync() => OpenSpotifySafeAsync();
    public Task PreviousTrackAsync() => OpenSpotifySafeAsync();

    private static async Task OpenSpotifySafeAsync()
    {
        try
        {
            await Browser.Default.OpenAsync(
                new Uri("https://open.spotify.com/"),
                BrowserLaunchMode.External);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Spotify open error: {ex.Message}");
        }
    }
}
