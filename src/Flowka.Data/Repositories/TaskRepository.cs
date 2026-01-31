using System.Text.Json;
using Flowka.Core.Constants;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;
using Flowka.Data.Context;

namespace Flowka.Data.Repositories;

/// <summary>
/// Repository pour les tâches
/// </summary>
public class TaskRepository : ITaskRepository
{
    private readonly FlowkaDatabase _database;

    public TaskRepository(FlowkaDatabase database)
    {
        _database = database;
    }

    public async Task<FlowkaTask?> GetByIdAsync(string id)
    {
        var entity = await _database.Database.Table<TaskEntity>()
            .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
        return entity != null ? MapToModel(entity) : null;
    }

    public async Task<IEnumerable<FlowkaTask>> GetAllAsync()
    {
        var entities = await _database.Database.Table<TaskEntity>().ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<FlowkaTask>> GetAllActiveAsync()
    {
        var entities = await _database.Database.Table<TaskEntity>()
            .Where(t => !t.IsDeleted)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<FlowkaTask> AddAsync(FlowkaTask entity)
    {
        var dbEntity = MapToEntity(entity);
        await _database.Database.InsertAsync(dbEntity);
        return entity;
    }

    public async Task<FlowkaTask> UpdateAsync(FlowkaTask entity)
    {
        entity.MarkAsModified();
        var dbEntity = MapToEntity(entity);
        await _database.Database.UpdateAsync(dbEntity);
        return entity;
    }

    public async Task DeleteAsync(string id)
    {
        await _database.Database.DeleteAsync<TaskEntity>(id);
    }

    public async Task SoftDeleteAsync(string id)
    {
        var entity = await _database.Database.Table<TaskEntity>().FirstOrDefaultAsync(t => t.Id == id);
        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            await _database.Database.UpdateAsync(entity);
        }
    }

    public async Task RestoreAsync(string id)
    {
        var entity = await _database.Database.Table<TaskEntity>().FirstOrDefaultAsync(t => t.Id == id);
        if (entity != null)
        {
            entity.IsDeleted = false;
            entity.DeletedAt = null;
            entity.UpdatedAt = DateTime.UtcNow;
            await _database.Database.UpdateAsync(entity);
        }
    }

    public async Task<int> CountAsync()
    {
        return await _database.Database.Table<TaskEntity>().Where(t => !t.IsDeleted).CountAsync();
    }

    public async Task<bool> ExistsAsync(string id)
    {
        return await _database.Database.Table<TaskEntity>().FirstOrDefaultAsync(t => t.Id == id) != null;
    }

    public async Task<IEnumerable<FlowkaTask>> GetByStatusAsync(FlowkaTaskStatus status)
    {
        var entities = await _database.Database.Table<TaskEntity>()
            .Where(t => !t.IsDeleted && t.Status == (int)status)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<FlowkaTask>> GetByProjectAsync(string projectId)
    {
        var entities = await _database.Database.Table<TaskEntity>()
            .Where(t => !t.IsDeleted && t.ProjectId == projectId)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<FlowkaTask>> GetByKanbanColumnAsync(string columnId)
    {
        var entities = await _database.Database.Table<TaskEntity>()
            .Where(t => !t.IsDeleted && t.KanbanColumnId == columnId)
            .OrderBy(t => t.KanbanOrder)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<FlowkaTask>> GetOverdueTasksAsync()
    {
        var now = DateTime.Now;
        var entities = await _database.Database.Table<TaskEntity>()
            .Where(t => !t.IsDeleted && t.DueDate != null && t.DueDate < now && t.Status != (int)FlowkaTaskStatus.Done)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<FlowkaTask>> GetDueSoonTasksAsync(int hoursAhead = 24)
    {
        var now = DateTime.Now;
        var deadline = now.AddHours(hoursAhead);
        var entities = await _database.Database.Table<TaskEntity>()
            .Where(t => !t.IsDeleted && t.DueDate != null && t.DueDate >= now && t.DueDate <= deadline && t.Status != (int)FlowkaTaskStatus.Done)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<FlowkaTask>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        var entities = await _database.Database.Table<TaskEntity>()
            .Where(t => !t.IsDeleted && t.DueDate != null && t.DueDate >= start && t.DueDate <= end)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<FlowkaTask>> SearchAsync(string query)
    {
        var lowerQuery = query.ToLowerInvariant();
        var entities = await _database.Database.Table<TaskEntity>()
            .Where(t => !t.IsDeleted)
            .ToListAsync();
        return entities
            .Where(t => t.Title.ToLowerInvariant().Contains(lowerQuery) ||
                        t.Description.ToLowerInvariant().Contains(lowerQuery))
            .Select(MapToModel);
    }

    public async Task<IEnumerable<FlowkaTask>> GetByTagAsync(string tag)
    {
        var entities = await _database.Database.Table<TaskEntity>()
            .Where(t => !t.IsDeleted)
            .ToListAsync();
        return entities
            .Where(t => DeserializeList(t.Tags).Contains(tag))
            .Select(MapToModel);
    }

    public async Task UpdateKanbanPositionAsync(string taskId, string columnId, int order)
    {
        var entity = await _database.Database.Table<TaskEntity>().FirstOrDefaultAsync(t => t.Id == taskId);
        if (entity != null)
        {
            entity.KanbanColumnId = columnId;
            entity.KanbanOrder = order;
            entity.UpdatedAt = DateTime.UtcNow;
            await _database.Database.UpdateAsync(entity);
        }
    }

    #region Mapping

    private static FlowkaTask MapToModel(TaskEntity entity)
    {
        return new FlowkaTask
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            Priority = (TaskPriority)entity.Priority,
            Status = (FlowkaTaskStatus)entity.Status,
            DueDate = entity.DueDate,
            StartDate = entity.StartDate,
            CompletedAt = entity.CompletedAt,
            EstimatedDuration = entity.EstimatedDurationTicks.HasValue ? TimeSpan.FromTicks(entity.EstimatedDurationTicks.Value) : null,
            ActualDuration = TimeSpan.FromTicks(entity.ActualDurationTicks),
            KanbanColumnId = entity.KanbanColumnId,
            KanbanOrder = entity.KanbanOrder,
            ProjectId = entity.ProjectId,
            ParentTaskId = entity.ParentTaskId,
            Recurrence = (RecurrenceType)entity.Recurrence,
            RecurrencePattern = entity.RecurrencePattern,
            Tags = DeserializeList(entity.Tags),
            Color = entity.Color,
            LinkedNoteIds = DeserializeList(entity.LinkedNoteIds),
            LinkedCalendarEventIds = DeserializeList(entity.LinkedCalendarEventIds),
            SubtaskIds = DeserializeList(entity.SubtaskIds),
            CompletionPercentage = entity.CompletionPercentage,
            ReminderIds = DeserializeList(entity.ReminderIds),
            ImageIds = DeserializeList(entity.ImageIds),
            ReminderTimes = DeserializeDateTimeList(entity.ReminderTimes),
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            IsDeleted = entity.IsDeleted,
            DeletedAt = entity.DeletedAt
        };
    }

    private static TaskEntity MapToEntity(FlowkaTask model)
    {
        return new TaskEntity
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            Priority = (int)model.Priority,
            Status = (int)model.Status,
            DueDate = model.DueDate,
            StartDate = model.StartDate,
            CompletedAt = model.CompletedAt,
            EstimatedDurationTicks = model.EstimatedDuration?.Ticks,
            ActualDurationTicks = model.ActualDuration.Ticks,
            KanbanColumnId = model.KanbanColumnId,
            KanbanOrder = model.KanbanOrder,
            ProjectId = model.ProjectId,
            ParentTaskId = model.ParentTaskId,
            Recurrence = (int)model.Recurrence,
            RecurrencePattern = model.RecurrencePattern,
            Tags = SerializeList(model.Tags),
            Color = model.Color,
            LinkedNoteIds = SerializeList(model.LinkedNoteIds),
            LinkedCalendarEventIds = SerializeList(model.LinkedCalendarEventIds),
            SubtaskIds = SerializeList(model.SubtaskIds),
            CompletionPercentage = model.CompletionPercentage,
            ReminderIds = SerializeList(model.ReminderIds),
            ImageIds = SerializeList(model.ImageIds),
            ReminderTimes = SerializeDateTimeList(model.ReminderTimes),
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            IsDeleted = model.IsDeleted,
            DeletedAt = model.DeletedAt
        };
    }

    private static string SerializeList(List<string> list) =>
        list.Count == 0 ? string.Empty : JsonSerializer.Serialize(list);

    private static List<string> DeserializeList(string json) =>
        string.IsNullOrEmpty(json) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();

    private static string SerializeDateTimeList(List<DateTime> list) =>
        list.Count == 0 ? string.Empty : JsonSerializer.Serialize(list);

    private static List<DateTime> DeserializeDateTimeList(string json) =>
        string.IsNullOrEmpty(json) ? new List<DateTime>() : JsonSerializer.Deserialize<List<DateTime>>(json) ?? new List<DateTime>();

    #endregion
}
