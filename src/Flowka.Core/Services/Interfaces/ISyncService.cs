namespace Flowka.Core.Services.Interfaces;

/// <summary>
/// Résultat d'une opération de synchronisation
/// </summary>
public class SyncResult
{
    public bool IsSuccess { get; set; }
    public int ItemsSynced { get; set; }
    public int Conflicts { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime SyncedAt { get; set; } = DateTime.UtcNow;

    public static SyncResult Success(int itemsSynced = 0) => new()
    {
        IsSuccess = true,
        ItemsSynced = itemsSynced
    };

    public static SyncResult Failure(string error) => new()
    {
        IsSuccess = false,
        ErrorMessage = error
    };
}

/// <summary>
/// État de la synchronisation
/// </summary>
public enum SyncState
{
    Idle,
    Syncing,
    Success,
    Error,
    Offline
}

/// <summary>
/// Service de synchronisation cloud (optionnel - premium feature)
/// </summary>
public interface ISyncService
{
    SyncState CurrentState { get; }
    DateTime? LastSyncDate { get; }
    bool IsEnabled { get; }

    event EventHandler<SyncState>? SyncStateChanged;
    event EventHandler<SyncResult>? SyncCompleted;

    Task<bool> EnableSyncAsync(string accountId);
    Task DisableSyncAsync();
    Task<SyncResult> SyncNowAsync();
    Task<SyncResult> SyncTasksAsync();
    Task<SyncResult> SyncNotesAsync();
    Task<SyncResult> SyncProjectsAsync();
    Task<SyncResult> SyncKanbanAsync();
    Task<SyncResult> SyncCalendarAsync();
    Task<bool> CheckConnectionAsync();
}

/// <summary>
/// Service d'exportation des données
/// </summary>
public interface IExportService
{
    Task<byte[]> ExportToJsonAsync();
    Task<byte[]> ExportToCsvAsync();
    Task<bool> ImportFromJsonAsync(byte[] data);
    Task<string> GetExportPathAsync();
}
