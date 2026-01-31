using CommunityToolkit.Mvvm.ComponentModel;

namespace Flowka.Core.Models;

/// <summary>
/// Modele de rappel pour les taches et evenements
/// </summary>
public partial class Reminder : BaseEntity
{
    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string? _description;

    [ObservableProperty]
    private DateTime _reminderDateTime;

    [ObservableProperty]
    private ReminderType _type = ReminderType.Notification;

    [ObservableProperty]
    private bool _isCompleted;

    [ObservableProperty]
    private DateTime? _completedAt;

    [ObservableProperty]
    private string? _linkedTaskId;

    [ObservableProperty]
    private string? _linkedEventId;

    [ObservableProperty]
    private ReminderRepeat _repeat = ReminderRepeat.None;

    [ObservableProperty]
    private DateTime? _repeatEndDate;

    [ObservableProperty]
    private bool _isSnoozed;

    [ObservableProperty]
    private DateTime? _snoozedUntil;

    /// <summary>
    /// Verifie si le rappel est du
    /// </summary>
    public bool IsDue => !IsCompleted && !IsSnoozed && ReminderDateTime <= DateTime.Now;

    /// <summary>
    /// Verifie si le rappel est en snooze actif
    /// </summary>
    public bool IsActivelySnoozed => IsSnoozed && SnoozedUntil.HasValue && SnoozedUntil.Value > DateTime.Now;

    /// <summary>
    /// Marque le rappel comme complete
    /// </summary>
    public void Complete()
    {
        IsCompleted = true;
        CompletedAt = DateTime.UtcNow;
        MarkAsModified();
    }

    /// <summary>
    /// Met en pause le rappel pour une duree donnee
    /// </summary>
    public void Snooze(TimeSpan duration)
    {
        IsSnoozed = true;
        SnoozedUntil = DateTime.Now.Add(duration);
        MarkAsModified();
    }

    /// <summary>
    /// Annule le snooze
    /// </summary>
    public void CancelSnooze()
    {
        IsSnoozed = false;
        SnoozedUntil = null;
        MarkAsModified();
    }
}

/// <summary>
/// Type de rappel
/// </summary>
public enum ReminderType
{
    Notification,   // Simple notification
    Alarm,          // Alarme sonore
    Email,          // Rappel par email (futur)
    Popup           // Fenetre popup
}

/// <summary>
/// Repetition du rappel
/// </summary>
public enum ReminderRepeat
{
    None,
    Daily,
    Weekly,
    Monthly,
    Yearly,
    Custom
}
