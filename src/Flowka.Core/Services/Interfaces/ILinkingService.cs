using Flowka.Core.Models;

namespace Flowka.Core.Services.Interfaces;

/// <summary>
/// Service for managing bidirectional links between entities.
/// </summary>
public interface ILinkingService
{
    /// <summary>
    /// Links a note to a task (bidirectional).
    /// </summary>
    Task LinkNoteToTaskAsync(string noteId, string taskId);

    /// <summary>
    /// Unlinks a note from a task (bidirectional).
    /// </summary>
    Task UnlinkNoteFromTaskAsync(string noteId, string taskId);

    /// <summary>
    /// Links a note to a calendar event (bidirectional).
    /// </summary>
    Task LinkNoteToCalendarEventAsync(string noteId, string eventId);

    /// <summary>
    /// Unlinks a note from a calendar event (bidirectional).
    /// </summary>
    Task UnlinkNoteFromCalendarEventAsync(string noteId, string eventId);

    /// <summary>
    /// Links a task to a calendar event (bidirectional).
    /// </summary>
    Task LinkTaskToCalendarEventAsync(string taskId, string eventId);

    /// <summary>
    /// Unlinks a task from a calendar event (bidirectional).
    /// </summary>
    Task UnlinkTaskFromCalendarEventAsync(string taskId, string eventId);

    /// <summary>
    /// Gets all notes linked to a task.
    /// </summary>
    Task<IEnumerable<Note>> GetNotesLinkedToTaskAsync(string taskId);

    /// <summary>
    /// Gets all tasks linked to a note.
    /// </summary>
    Task<IEnumerable<FlowkaTask>> GetTasksLinkedToNoteAsync(string noteId);

    /// <summary>
    /// Gets all calendar events linked to a note.
    /// </summary>
    Task<IEnumerable<CalendarEvent>> GetCalendarEventsLinkedToNoteAsync(string noteId);

    /// <summary>
    /// Gets all calendar events linked to a task.
    /// </summary>
    Task<IEnumerable<CalendarEvent>> GetCalendarEventsLinkedToTaskAsync(string taskId);

    /// <summary>
    /// Gets all notes linked to a calendar event.
    /// </summary>
    Task<IEnumerable<Note>> GetNotesLinkedToCalendarEventAsync(string eventId);

    /// <summary>
    /// Gets the task linked to a calendar event.
    /// </summary>
    Task<FlowkaTask?> GetTaskLinkedToCalendarEventAsync(string eventId);

    /// <summary>
    /// Creates a calendar event from a task and links them.
    /// </summary>
    Task<CalendarEvent> CreateCalendarEventFromTaskAsync(FlowkaTask task);

    /// <summary>
    /// Removes all links for an entity when it's deleted.
    /// </summary>
    Task RemoveAllLinksForNoteAsync(string noteId);

    /// <summary>
    /// Removes all links for an entity when it's deleted.
    /// </summary>
    Task RemoveAllLinksForTaskAsync(string taskId);

    /// <summary>
    /// Removes all links for an entity when it's deleted.
    /// </summary>
    Task RemoveAllLinksForCalendarEventAsync(string eventId);
}
