using CommunityToolkit.Mvvm.ComponentModel;
using Flowka.Core.Constants;

namespace Flowka.Core.Models;

/// <summary>
/// Événement de calendrier
/// </summary>
public partial class CalendarEvent : BaseEntity
{
    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string? _description;

    [ObservableProperty]
    private DateTime _startDateTime;

    [ObservableProperty]
    private DateTime _endDateTime;

    [ObservableProperty]
    private bool _isAllDay;

    [ObservableProperty]
    private string _color = FlowkaColors.Primary500;

    [ObservableProperty]
    private string? _location;

    [ObservableProperty]
    private string? _linkedTaskId;

    [ObservableProperty]
    private List<string> _linkedNoteIds = new();

    [ObservableProperty]
    private string? _projectId;

    [ObservableProperty]
    private RecurrenceType _recurrence = RecurrenceType.None;

    [ObservableProperty]
    private string? _recurrencePattern;

    [ObservableProperty]
    private DateTime? _recurrenceEndDate;

    [ObservableProperty]
    private List<DateTime> _reminderTimes = new();

    [ObservableProperty]
    private bool _isCompleted;

    [ObservableProperty]
    private string? _externalId;

    [ObservableProperty]
    private string? _externalSource;

    /// <summary>
    /// Durée de l'événement
    /// </summary>
    public TimeSpan Duration => EndDateTime - StartDateTime;

    /// <summary>
    /// Vérifie si l'événement est en cours
    /// </summary>
    public bool IsOngoing => DateTime.Now >= StartDateTime && DateTime.Now <= EndDateTime;

    /// <summary>
    /// Vérifie si l'événement est passé
    /// </summary>
    public bool IsPast => DateTime.Now > EndDateTime;

    /// <summary>
    /// Vérifie si l'événement se produit à une date donnée
    /// </summary>
    public bool OccursOn(DateTime date)
    {
        if (IsAllDay)
        {
            return StartDateTime.Date <= date.Date && EndDateTime.Date >= date.Date;
        }
        return StartDateTime.Date == date.Date || EndDateTime.Date == date.Date ||
               (StartDateTime.Date < date.Date && EndDateTime.Date > date.Date);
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
    /// Lie une tâche à l'événement
    /// </summary>
    public void LinkTask(string taskId)
    {
        LinkedTaskId = taskId;
        MarkAsModified();
    }

    /// <summary>
    /// Retire le lien vers la tâche
    /// </summary>
    public void UnlinkTask()
    {
        LinkedTaskId = null;
        MarkAsModified();
    }

    /// <summary>
    /// Vérifie si l'événement a des liens
    /// </summary>
    public bool HasLinks => !string.IsNullOrEmpty(LinkedTaskId) || LinkedNoteIds.Count > 0;

    /// <summary>
    /// Nombre total de liens
    /// </summary>
    public int TotalLinksCount => (string.IsNullOrEmpty(LinkedTaskId) ? 0 : 1) + LinkedNoteIds.Count;

    /// <summary>
    /// Crée un événement à partir d'une tâche
    /// </summary>
    public static CalendarEvent FromTask(FlowkaTask task)
    {
        return new CalendarEvent
        {
            Title = task.Title,
            Description = task.Description,
            StartDateTime = task.DueDate ?? DateTime.Today,
            EndDateTime = (task.DueDate ?? DateTime.Today).Add(task.EstimatedDuration ?? TimeSpan.FromHours(1)),
            LinkedTaskId = task.Id,
            ProjectId = task.ProjectId,
            Color = task.Color ?? FlowkaColors.Primary500
        };
    }
}
