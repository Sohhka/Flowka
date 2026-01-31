using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.Services;

/// <summary>
/// Service Google Calendar - Synchronise les événements Google Calendar avec Flowka.
/// Nécessite un compte Google lié et des credentials API Google Cloud.
/// TODO: Configurer les credentials Google Cloud dans les paramètres de l'application.
/// </summary>
public class GoogleCalendarService : IGoogleCalendarService
{
    private readonly ISettingsService _settingsService;
    private readonly ICalendarRepository _calendarRepository;
    private bool _isConnected;

    public bool IsConnected => _isConnected;
    public DateTime? LastSyncDate => _lastSyncDate;

    private DateTime? _lastSyncDate;

    public GoogleCalendarService(
        ISettingsService settingsService,
        ICalendarRepository calendarRepository)
    {
        _settingsService = settingsService;
        _calendarRepository = calendarRepository;
        _isConnected = _settingsService.Get("connected_google", false);
        var lastSync = _settingsService.Get<string?>("google_calendar_last_sync", null);
        if (!string.IsNullOrEmpty(lastSync) && DateTime.TryParse(lastSync, out var dt))
            _lastSyncDate = dt;
    }

    public async Task<bool> ConnectAsync()
    {
        _isConnected = _settingsService.Get("connected_google", false);
        if (!_isConnected)
        {
            // Rediriger vers la page Profil pour lier le compte Google
            return false;
        }
        return true;
    }

    public Task DisconnectAsync()
    {
        _isConnected = false;
        return Task.CompletedTask;
    }

    public async Task<GoogleCalendarSyncResult> SyncAsync()
    {
        if (!_isConnected)
        {
            return new GoogleCalendarSyncResult
            {
                Success = false,
                ErrorMessage = "Compte Google non connecté. Liez votre compte Google depuis la page Profil."
            };
        }

        try
        {
            // Synchroniser les 30 prochains jours
            var from = DateTime.Today;
            var to = from.AddDays(30);

            var googleEvents = await FetchEventsAsync(from, to);
            var importedCount = 0;
            var updatedCount = 0;

            foreach (var googleEvent in googleEvents)
            {
                // Vérifier si l'événement existe déjà (par ExternalId)
                var existingEvents = await _calendarRepository.GetByDateRangeAsync(
                    googleEvent.StartDateTime.Date,
                    googleEvent.EndDateTime.Date);

                var existing = existingEvents.FirstOrDefault(e =>
                    e.ExternalId == googleEvent.ExternalId &&
                    e.ExternalSource == "google");

                if (existing != null)
                {
                    // Mettre à jour
                    existing.Title = googleEvent.Title;
                    existing.Description = googleEvent.Description;
                    existing.StartDateTime = googleEvent.StartDateTime;
                    existing.EndDateTime = googleEvent.EndDateTime;
                    existing.IsAllDay = googleEvent.IsAllDay;
                    existing.Location = googleEvent.Location;
                    await _calendarRepository.UpdateAsync(existing);
                    updatedCount++;
                }
                else
                {
                    // Importer
                    await _calendarRepository.AddAsync(googleEvent);
                    importedCount++;
                }
            }

            _lastSyncDate = DateTime.UtcNow;
            await _settingsService.SetAsync("google_calendar_last_sync", _lastSyncDate.Value.ToString("O"));

            return new GoogleCalendarSyncResult
            {
                Success = true,
                ImportedCount = importedCount,
                UpdatedCount = updatedCount
            };
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Google Calendar sync error: {ex.Message}");
            return new GoogleCalendarSyncResult
            {
                Success = false,
                ErrorMessage = $"Erreur de synchronisation: {ex.Message}"
            };
        }
    }

    public Task<IEnumerable<CalendarEvent>> FetchEventsAsync(DateTime from, DateTime to)
    {
        // Placeholder - sera remplacé par l'appel API Google Calendar réel
        // Nécessite: Google.Apis.Calendar.v3 NuGet package + OAuth2 credentials
        return Task.FromResult<IEnumerable<CalendarEvent>>(Array.Empty<CalendarEvent>());
    }
}
