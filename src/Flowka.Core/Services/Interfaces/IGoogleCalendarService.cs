using Flowka.Core.Models;

namespace Flowka.Core.Services.Interfaces;

/// <summary>
/// Résultat de synchronisation Google Calendar
/// </summary>
public class GoogleCalendarSyncResult
{
    public bool Success { get; set; }
    public int ImportedCount { get; set; }
    public int UpdatedCount { get; set; }
    public int DeletedCount { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Service de synchronisation avec Google Calendar.
/// Nécessite un compte Google lié dans le profil.
/// </summary>
public interface IGoogleCalendarService
{
    bool IsConnected { get; }
    DateTime? LastSyncDate { get; }
    Task<bool> ConnectAsync();
    Task DisconnectAsync();
    Task<GoogleCalendarSyncResult> SyncAsync();
    Task<IEnumerable<CalendarEvent>> FetchEventsAsync(DateTime from, DateTime to);
}
