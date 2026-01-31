using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;
using Flowka.Data.Context;

namespace Flowka.App.Services;

/// <summary>
/// Service pour gerer les rappels
/// </summary>
public class ReminderService : IReminderService
{
    private readonly FlowkaDatabase _database;
    private readonly ITaskRepository _taskRepository;

    public ReminderService(FlowkaDatabase database, ITaskRepository taskRepository)
    {
        _database = database;
        _taskRepository = taskRepository;
    }

    public async Task<Reminder> CreateReminderAsync(Reminder reminder)
    {
        var entity = MapToEntity(reminder);
        await _database.Database.InsertAsync(entity);
        return reminder;
    }

    public async Task<Reminder?> GetReminderAsync(string reminderId)
    {
        var entity = await _database.Database.Table<ReminderEntity>()
            .FirstOrDefaultAsync(r => r.Id == reminderId && !r.IsDeleted);

        return entity != null ? MapToModel(entity) : null;
    }

    public async Task<IEnumerable<Reminder>> GetActiveRemindersAsync()
    {
        var entities = await _database.Database.Table<ReminderEntity>()
            .Where(r => !r.IsDeleted && !r.IsCompleted)
            .OrderBy(r => r.ReminderDateTime)
            .ToListAsync();

        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<Reminder>> GetDueRemindersAsync()
    {
        var now = DateTime.Now;
        var entities = await _database.Database.Table<ReminderEntity>()
            .Where(r => !r.IsDeleted && !r.IsCompleted && r.ReminderDateTime <= now)
            .ToListAsync();

        // Filtrer les rappels en snooze actif
        return entities
            .Select(MapToModel)
            .Where(r => !r.IsActivelySnoozed);
    }

    public async Task<IEnumerable<Reminder>> GetRemindersForTaskAsync(string taskId)
    {
        var entities = await _database.Database.Table<ReminderEntity>()
            .Where(r => r.LinkedTaskId == taskId && !r.IsDeleted)
            .OrderBy(r => r.ReminderDateTime)
            .ToListAsync();

        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<Reminder>> GetRemindersForEventAsync(string eventId)
    {
        var entities = await _database.Database.Table<ReminderEntity>()
            .Where(r => r.LinkedEventId == eventId && !r.IsDeleted)
            .OrderBy(r => r.ReminderDateTime)
            .ToListAsync();

        return entities.Select(MapToModel);
    }

    public async Task<Reminder> UpdateReminderAsync(Reminder reminder)
    {
        reminder.MarkAsModified();
        var entity = MapToEntity(reminder);
        await _database.Database.UpdateAsync(entity);
        return reminder;
    }

    public async Task DeleteReminderAsync(string reminderId)
    {
        var entity = await _database.Database.Table<ReminderEntity>()
            .FirstOrDefaultAsync(r => r.Id == reminderId);

        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            await _database.Database.UpdateAsync(entity);
        }
    }

    public async Task CompleteReminderAsync(string reminderId)
    {
        var entity = await _database.Database.Table<ReminderEntity>()
            .FirstOrDefaultAsync(r => r.Id == reminderId);

        if (entity != null)
        {
            entity.IsCompleted = true;
            entity.CompletedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            await _database.Database.UpdateAsync(entity);
        }
    }

    public async Task SnoozeReminderAsync(string reminderId, TimeSpan duration)
    {
        var entity = await _database.Database.Table<ReminderEntity>()
            .FirstOrDefaultAsync(r => r.Id == reminderId);

        if (entity != null)
        {
            entity.IsSnoozed = true;
            entity.SnoozedUntil = DateTime.Now.Add(duration);
            entity.UpdatedAt = DateTime.UtcNow;
            await _database.Database.UpdateAsync(entity);
        }
    }

    public async Task<Reminder> CreateQuickReminderForTaskAsync(string taskId, DateTime reminderTime, string? title = null)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        var reminderTitle = title ?? (task != null ? $"Rappel: {task.Title}" : "Rappel");

        var reminder = new Reminder
        {
            Title = reminderTitle,
            ReminderDateTime = reminderTime,
            LinkedTaskId = taskId,
            Type = ReminderType.Notification
        };

        await CreateReminderAsync(reminder);

        // Ajouter le rappel a la tache
        if (task != null)
        {
            task.AddReminder(reminder.Id);
            await _taskRepository.UpdateAsync(task);
        }

        return reminder;
    }

    public Task ScheduleNotificationsAsync()
    {
        // TODO: Implementer la planification des notifications natives
        // Pour l'instant, les rappels sont verifies au demarrage et periodiquement
        return Task.CompletedTask;
    }

    #region Mapping

    private static Reminder MapToModel(ReminderEntity entity)
    {
        return new Reminder
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            ReminderDateTime = entity.ReminderDateTime,
            Type = (ReminderType)entity.Type,
            IsCompleted = entity.IsCompleted,
            CompletedAt = entity.CompletedAt,
            LinkedTaskId = entity.LinkedTaskId,
            LinkedEventId = entity.LinkedEventId,
            Repeat = (ReminderRepeat)entity.Repeat,
            RepeatEndDate = entity.RepeatEndDate,
            IsSnoozed = entity.IsSnoozed,
            SnoozedUntil = entity.SnoozedUntil,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            IsDeleted = entity.IsDeleted,
            DeletedAt = entity.DeletedAt
        };
    }

    private static ReminderEntity MapToEntity(Reminder model)
    {
        return new ReminderEntity
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            ReminderDateTime = model.ReminderDateTime,
            Type = (int)model.Type,
            IsCompleted = model.IsCompleted,
            CompletedAt = model.CompletedAt,
            LinkedTaskId = model.LinkedTaskId,
            LinkedEventId = model.LinkedEventId,
            Repeat = (int)model.Repeat,
            RepeatEndDate = model.RepeatEndDate,
            IsSnoozed = model.IsSnoozed,
            SnoozedUntil = model.SnoozedUntil,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            IsDeleted = model.IsDeleted,
            DeletedAt = model.DeletedAt
        };
    }

    #endregion
}
