using CommunityToolkit.Mvvm.ComponentModel;
using Flowka.Core.Constants;

namespace Flowka.Core.Models;

/// <summary>
/// Modèle de tâche principal
/// </summary>
public partial class FlowkaTask : BaseEntity
{
    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private TaskPriority _priority = TaskPriority.Medium;

    [ObservableProperty]
    private FlowkaTaskStatus _status = FlowkaTaskStatus.Todo;

    [ObservableProperty]
    private DateTime? _dueDate;

    [ObservableProperty]
    private DateTime? _startDate;

    [ObservableProperty]
    private DateTime? _completedAt;

    [ObservableProperty]
    private TimeSpan? _estimatedDuration;

    [ObservableProperty]
    private TimeSpan _actualDuration = TimeSpan.Zero;

    [ObservableProperty]
    private string? _kanbanColumnId;

    [ObservableProperty]
    private int _kanbanOrder;

    [ObservableProperty]
    private string? _projectId;

    [ObservableProperty]
    private string? _parentTaskId;

    [ObservableProperty]
    private RecurrenceType _recurrence = RecurrenceType.None;

    [ObservableProperty]
    private string? _recurrencePattern;

    [ObservableProperty]
    private List<string> _tags = new();

    [ObservableProperty]
    private string? _color;

    [ObservableProperty]
    private List<string> _linkedNoteIds = new();

    [ObservableProperty]
    private List<string> _linkedCalendarEventIds = new();

    [ObservableProperty]
    private List<string> _subtaskIds = new();

    [ObservableProperty]
    private int _completionPercentage;

    [ObservableProperty]
    private List<string> _reminderIds = new();

    [ObservableProperty]
    private List<string> _imageIds = new();

    [ObservableProperty]
    private string? _firstImagePath;

    [ObservableProperty]
    private List<DateTime> _reminderTimes = new();

    /// <summary>
    /// Verifie si la tache a des rappels
    /// </summary>
    public bool HasReminders => ReminderIds.Count > 0 || ReminderTimes.Count > 0;

    /// <summary>
    /// Verifie si la tache a des images
    /// </summary>
    public bool HasImages => ImageIds.Count > 0;

    /// <summary>
    /// Nombre d'images
    /// </summary>
    public int ImageCount => ImageIds.Count;

    /// <summary>
    /// Ajoute un rappel a la tache
    /// </summary>
    public void AddReminder(string reminderId)
    {
        if (!ReminderIds.Contains(reminderId))
        {
            ReminderIds.Add(reminderId);
            MarkAsModified();
        }
    }

    /// <summary>
    /// Retire un rappel de la tache
    /// </summary>
    public void RemoveReminder(string reminderId)
    {
        if (ReminderIds.Remove(reminderId))
        {
            MarkAsModified();
        }
    }

    /// <summary>
    /// Ajoute une heure de rappel simple
    /// </summary>
    public void AddReminderTime(DateTime reminderTime)
    {
        if (!ReminderTimes.Contains(reminderTime))
        {
            ReminderTimes.Add(reminderTime);
            MarkAsModified();
        }
    }

    /// <summary>
    /// Retire une heure de rappel
    /// </summary>
    public void RemoveReminderTime(DateTime reminderTime)
    {
        if (ReminderTimes.Remove(reminderTime))
        {
            MarkAsModified();
        }
    }

    /// <summary>
    /// Ajoute une image a la tache
    /// </summary>
    public void AddImage(string imageId)
    {
        if (!ImageIds.Contains(imageId))
        {
            ImageIds.Add(imageId);
            MarkAsModified();
        }
    }

    /// <summary>
    /// Retire une image de la tache
    /// </summary>
    public void RemoveImage(string imageId)
    {
        if (ImageIds.Remove(imageId))
        {
            MarkAsModified();
        }
    }

    /// <summary>
    /// Vérifie si la tâche est en retard
    /// </summary>
    public bool IsOverdue => DueDate.HasValue &&
                             DueDate.Value < DateTime.Now &&
                             Status != FlowkaTaskStatus.Done &&
                             Status != FlowkaTaskStatus.Archived;

    /// <summary>
    /// Vérifie si la tâche est proche de l'échéance (dans les 24h)
    /// </summary>
    public bool IsDueSoon => DueDate.HasValue &&
                             !IsOverdue &&
                             DueDate.Value <= DateTime.Now.AddHours(24) &&
                             Status != FlowkaTaskStatus.Done;

    /// <summary>
    /// Marque la tâche comme terminée
    /// </summary>
    public void MarkAsCompleted()
    {
        Status = FlowkaTaskStatus.Done;
        CompletedAt = DateTime.UtcNow;
        CompletionPercentage = 100;
        MarkAsModified();
    }

    /// <summary>
    /// Réouvre la tâche
    /// </summary>
    public void Reopen()
    {
        Status = FlowkaTaskStatus.Todo;
        CompletedAt = null;
        CompletionPercentage = 0;
        MarkAsModified();
    }

    /// <summary>
    /// Ajoute une note liée
    /// </summary>
    public void LinkNote(string noteId)
    {
        if (!LinkedNoteIds.Contains(noteId))
        {
            LinkedNoteIds.Add(noteId);
            MarkAsModified();
        }
    }

    /// <summary>
    /// Retire une note liée
    /// </summary>
    public void UnlinkNote(string noteId)
    {
        if (LinkedNoteIds.Remove(noteId))
        {
            MarkAsModified();
        }
    }

    /// <summary>
    /// Ajoute un événement de calendrier lié
    /// </summary>
    public void LinkCalendarEvent(string eventId)
    {
        if (!LinkedCalendarEventIds.Contains(eventId))
        {
            LinkedCalendarEventIds.Add(eventId);
            MarkAsModified();
        }
    }

    /// <summary>
    /// Retire un événement de calendrier lié
    /// </summary>
    public void UnlinkCalendarEvent(string eventId)
    {
        if (LinkedCalendarEventIds.Remove(eventId))
        {
            MarkAsModified();
        }
    }

    /// <summary>
    /// Vérifie si la tâche a des liens
    /// </summary>
    public bool HasLinks => LinkedNoteIds.Count > 0 || LinkedCalendarEventIds.Count > 0;

    /// <summary>
    /// Nombre total de liens
    /// </summary>
    public int TotalLinksCount => LinkedNoteIds.Count + LinkedCalendarEventIds.Count;
}
