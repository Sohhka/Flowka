namespace Flowka.Core.Services.Interfaces;

/// <summary>
/// Informations sur le morceau en cours de lecture
/// </summary>
public class SpotifyTrackInfo
{
    public string TrackName { get; set; } = string.Empty;
    public string ArtistName { get; set; } = string.Empty;
    public string AlbumName { get; set; } = string.Empty;
    public string? AlbumArtUrl { get; set; }
    public bool IsPlaying { get; set; }
    public int DurationMs { get; set; }
    public int ProgressMs { get; set; }
}

/// <summary>
/// Service d'intégration Spotify
/// </summary>
public interface ISpotifyService
{
    bool IsConnected { get; }
    Task<bool> ConnectAsync();
    Task DisconnectAsync();
    Task<SpotifyTrackInfo?> GetCurrentTrackAsync();
    Task PlayAsync();
    Task PauseAsync();
    Task NextTrackAsync();
    Task PreviousTrackAsync();
}
