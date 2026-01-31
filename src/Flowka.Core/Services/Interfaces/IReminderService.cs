using Flowka.Core.Models;

namespace Flowka.Core.Services.Interfaces;

/// <summary>
/// Service pour gerer les rappels
/// </summary>
public interface IReminderService
{
    /// <summary>
    /// Cree un nouveau rappel
    /// </summary>
    Task<Reminder> CreateReminderAsync(Reminder reminder);

    /// <summary>
    /// Recupere un rappel par son ID
    /// </summary>
    Task<Reminder?> GetReminderAsync(string reminderId);

    /// <summary>
    /// Recupere tous les rappels actifs
    /// </summary>
    Task<IEnumerable<Reminder>> GetActiveRemindersAsync();

    /// <summary>
    /// Recupere les rappels dus (a afficher)
    /// </summary>
    Task<IEnumerable<Reminder>> GetDueRemindersAsync();

    /// <summary>
    /// Recupere les rappels d'une tache
    /// </summary>
    Task<IEnumerable<Reminder>> GetRemindersForTaskAsync(string taskId);

    /// <summary>
    /// Recupere les rappels d'un evenement
    /// </summary>
    Task<IEnumerable<Reminder>> GetRemindersForEventAsync(string eventId);

    /// <summary>
    /// Met a jour un rappel
    /// </summary>
    Task<Reminder> UpdateReminderAsync(Reminder reminder);

    /// <summary>
    /// Supprime un rappel
    /// </summary>
    Task DeleteReminderAsync(string reminderId);

    /// <summary>
    /// Marque un rappel comme complete
    /// </summary>
    Task CompleteReminderAsync(string reminderId);

    /// <summary>
    /// Met en pause un rappel
    /// </summary>
    Task SnoozeReminderAsync(string reminderId, TimeSpan duration);

    /// <summary>
    /// Cree un rappel rapide pour une tache
    /// </summary>
    Task<Reminder> CreateQuickReminderForTaskAsync(string taskId, DateTime reminderTime, string? title = null);

    /// <summary>
    /// Planifie les notifications pour les rappels
    /// </summary>
    Task ScheduleNotificationsAsync();
}
