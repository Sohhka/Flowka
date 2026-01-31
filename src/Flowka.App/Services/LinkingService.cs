using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.Services;

/// <summary>
/// Service for managing bidirectional links between entities.
/// </summary>
public class LinkingService : ILinkingService
{
    private readonly INoteRepository _noteRepository;
    private readonly ITaskRepository _taskRepository;
    private readonly ICalendarRepository _calendarRepository;

    public LinkingService(
        INoteRepository noteRepository,
        ITaskRepository taskRepository,
        ICalendarRepository calendarRepository)
    {
        _noteRepository = noteRepository;
        _taskRepository = taskRepository;
        _calendarRepository = calendarRepository;
    }

    public async Task LinkNoteToTaskAsync(string noteId, string taskId)
    {
        var note = await _noteRepository.GetByIdAsync(noteId);
        var task = await _taskRepository.GetByIdAsync(taskId);

        if (note == null || task == null)
            return;

        note.LinkTask(taskId);
        task.LinkNote(noteId);

        await _noteRepository.UpdateAsync(note);
        await _taskRepository.UpdateAsync(task);
    }

    public async Task UnlinkNoteFromTaskAsync(string noteId, string taskId)
    {
        var note = await _noteRepository.GetByIdAsync(noteId);
        var task = await _taskRepository.GetByIdAsync(taskId);

        if (note != null)
        {
            note.UnlinkTask(taskId);
            await _noteRepository.UpdateAsync(note);
        }

        if (task != null)
        {
            task.UnlinkNote(noteId);
            await _taskRepository.UpdateAsync(task);
        }
    }

    public async Task LinkNoteToCalendarEventAsync(string noteId, string eventId)
    {
        var note = await _noteRepository.GetByIdAsync(noteId);
        var calendarEvent = await _calendarRepository.GetByIdAsync(eventId);

        if (note == null || calendarEvent == null)
            return;

        note.LinkCalendarEvent(eventId);
        calendarEvent.LinkNote(noteId);

        await _noteRepository.UpdateAsync(note);
        await _calendarRepository.UpdateAsync(calendarEvent);
    }

    public async Task UnlinkNoteFromCalendarEventAsync(string noteId, string eventId)
    {
        var note = await _noteRepository.GetByIdAsync(noteId);
        var calendarEvent = await _calendarRepository.GetByIdAsync(eventId);

        if (note != null)
        {
            note.UnlinkCalendarEvent(eventId);
            await _noteRepository.UpdateAsync(note);
        }

        if (calendarEvent != null)
        {
            calendarEvent.UnlinkNote(noteId);
            await _calendarRepository.UpdateAsync(calendarEvent);
        }
    }

    public async Task LinkTaskToCalendarEventAsync(string taskId, string eventId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        var calendarEvent = await _calendarRepository.GetByIdAsync(eventId);

        if (task == null || calendarEvent == null)
            return;

        task.LinkCalendarEvent(eventId);
        calendarEvent.LinkTask(taskId);

        await _taskRepository.UpdateAsync(task);
        await _calendarRepository.UpdateAsync(calendarEvent);
    }

    public async Task UnlinkTaskFromCalendarEventAsync(string taskId, string eventId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        var calendarEvent = await _calendarRepository.GetByIdAsync(eventId);

        if (task != null)
        {
            task.UnlinkCalendarEvent(eventId);
            await _taskRepository.UpdateAsync(task);
        }

        if (calendarEvent != null && calendarEvent.LinkedTaskId == taskId)
        {
            calendarEvent.UnlinkTask();
            await _calendarRepository.UpdateAsync(calendarEvent);
        }
    }

    public async Task<IEnumerable<Note>> GetNotesLinkedToTaskAsync(string taskId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        if (task == null || task.LinkedNoteIds.Count == 0)
            return Enumerable.Empty<Note>();

        var notes = new List<Note>();
        foreach (var noteId in task.LinkedNoteIds)
        {
            var note = await _noteRepository.GetByIdAsync(noteId);
            if (note != null)
                notes.Add(note);
        }
        return notes;
    }

    public async Task<IEnumerable<FlowkaTask>> GetTasksLinkedToNoteAsync(string noteId)
    {
        var note = await _noteRepository.GetByIdAsync(noteId);
        if (note == null || note.LinkedTaskIds.Count == 0)
            return Enumerable.Empty<FlowkaTask>();

        var tasks = new List<FlowkaTask>();
        foreach (var taskId in note.LinkedTaskIds)
        {
            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task != null)
                tasks.Add(task);
        }
        return tasks;
    }

    public async Task<IEnumerable<CalendarEvent>> GetCalendarEventsLinkedToNoteAsync(string noteId)
    {
        var note = await _noteRepository.GetByIdAsync(noteId);
        if (note == null || note.LinkedCalendarEventIds.Count == 0)
            return Enumerable.Empty<CalendarEvent>();

        var events = new List<CalendarEvent>();
        foreach (var eventId in note.LinkedCalendarEventIds)
        {
            var calendarEvent = await _calendarRepository.GetByIdAsync(eventId);
            if (calendarEvent != null)
                events.Add(calendarEvent);
        }
        return events;
    }

    public async Task<IEnumerable<CalendarEvent>> GetCalendarEventsLinkedToTaskAsync(string taskId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        if (task == null || task.LinkedCalendarEventIds.Count == 0)
            return Enumerable.Empty<CalendarEvent>();

        var events = new List<CalendarEvent>();
        foreach (var eventId in task.LinkedCalendarEventIds)
        {
            var calendarEvent = await _calendarRepository.GetByIdAsync(eventId);
            if (calendarEvent != null)
                events.Add(calendarEvent);
        }
        return events;
    }

    public async Task<IEnumerable<Note>> GetNotesLinkedToCalendarEventAsync(string eventId)
    {
        var calendarEvent = await _calendarRepository.GetByIdAsync(eventId);
        if (calendarEvent == null || calendarEvent.LinkedNoteIds.Count == 0)
            return Enumerable.Empty<Note>();

        var notes = new List<Note>();
        foreach (var noteId in calendarEvent.LinkedNoteIds)
        {
            var note = await _noteRepository.GetByIdAsync(noteId);
            if (note != null)
                notes.Add(note);
        }
        return notes;
    }

    public async Task<FlowkaTask?> GetTaskLinkedToCalendarEventAsync(string eventId)
    {
        var calendarEvent = await _calendarRepository.GetByIdAsync(eventId);
        if (calendarEvent == null || string.IsNullOrEmpty(calendarEvent.LinkedTaskId))
            return null;

        return await _taskRepository.GetByIdAsync(calendarEvent.LinkedTaskId);
    }

    public async Task<CalendarEvent> CreateCalendarEventFromTaskAsync(FlowkaTask task)
    {
        var calendarEvent = CalendarEvent.FromTask(task);
        await _calendarRepository.AddAsync(calendarEvent);

        // Link bidirectionally
        task.LinkCalendarEvent(calendarEvent.Id);
        await _taskRepository.UpdateAsync(task);

        return calendarEvent;
    }

    public async Task RemoveAllLinksForNoteAsync(string noteId)
    {
        var note = await _noteRepository.GetByIdAsync(noteId);
        if (note == null) return;

        // Remove from all linked tasks
        foreach (var taskId in note.LinkedTaskIds.ToList())
        {
            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task != null)
            {
                task.UnlinkNote(noteId);
                await _taskRepository.UpdateAsync(task);
            }
        }

        // Remove from all linked calendar events
        foreach (var eventId in note.LinkedCalendarEventIds.ToList())
        {
            var calendarEvent = await _calendarRepository.GetByIdAsync(eventId);
            if (calendarEvent != null)
            {
                calendarEvent.UnlinkNote(noteId);
                await _calendarRepository.UpdateAsync(calendarEvent);
            }
        }
    }

    public async Task RemoveAllLinksForTaskAsync(string taskId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        if (task == null) return;

        // Remove from all linked notes
        foreach (var noteId in task.LinkedNoteIds.ToList())
        {
            var note = await _noteRepository.GetByIdAsync(noteId);
            if (note != null)
            {
                note.UnlinkTask(taskId);
                await _noteRepository.UpdateAsync(note);
            }
        }

        // Remove from all linked calendar events
        foreach (var eventId in task.LinkedCalendarEventIds.ToList())
        {
            var calendarEvent = await _calendarRepository.GetByIdAsync(eventId);
            if (calendarEvent != null && calendarEvent.LinkedTaskId == taskId)
            {
                calendarEvent.UnlinkTask();
                await _calendarRepository.UpdateAsync(calendarEvent);
            }
        }
    }

    public async Task RemoveAllLinksForCalendarEventAsync(string eventId)
    {
        var calendarEvent = await _calendarRepository.GetByIdAsync(eventId);
        if (calendarEvent == null) return;

        // Remove from linked task
        if (!string.IsNullOrEmpty(calendarEvent.LinkedTaskId))
        {
            var task = await _taskRepository.GetByIdAsync(calendarEvent.LinkedTaskId);
            if (task != null)
            {
                task.UnlinkCalendarEvent(eventId);
                await _taskRepository.UpdateAsync(task);
            }
        }

        // Remove from all linked notes
        foreach (var noteId in calendarEvent.LinkedNoteIds.ToList())
        {
            var note = await _noteRepository.GetByIdAsync(noteId);
            if (note != null)
            {
                note.UnlinkCalendarEvent(eventId);
                await _noteRepository.UpdateAsync(note);
            }
        }
    }
}
