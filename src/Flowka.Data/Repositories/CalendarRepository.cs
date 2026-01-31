using System.Text.Json;
using Flowka.Core.Constants;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;
using Flowka.Data.Context;

namespace Flowka.Data.Repositories;

/// <summary>
/// Repository pour les événements du calendrier
/// </summary>
public class CalendarRepository : ICalendarRepository
{
    private readonly FlowkaDatabase _database;

    public CalendarRepository(FlowkaDatabase database)
    {
        _database = database;
    }

    public async Task<CalendarEvent?> GetByIdAsync(string id)
    {
        var entity = await _database.Database.Table<CalendarEventEntity>()
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
        return entity != null ? MapToModel(entity) : null;
    }

    public async Task<IEnumerable<CalendarEvent>> GetAllAsync()
    {
        var entities = await _database.Database.Table<CalendarEventEntity>().ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<CalendarEvent>> GetAllActiveAsync()
    {
        var entities = await _database.Database.Table<CalendarEventEntity>()
            .Where(e => !e.IsDeleted)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<CalendarEvent> AddAsync(CalendarEvent entity)
    {
        var dbEntity = MapToEntity(entity);
        await _database.Database.InsertAsync(dbEntity);
        return entity;
    }

    public async Task<CalendarEvent> UpdateAsync(CalendarEvent entity)
    {
        entity.MarkAsModified();
        var dbEntity = MapToEntity(entity);
        await _database.Database.UpdateAsync(dbEntity);
        return entity;
    }

    public async Task DeleteAsync(string id)
    {
        await _database.Database.DeleteAsync<CalendarEventEntity>(id);
    }

    public async Task SoftDeleteAsync(string id)
    {
        var entity = await _database.Database.Table<CalendarEventEntity>().FirstOrDefaultAsync(e => e.Id == id);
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
        var entity = await _database.Database.Table<CalendarEventEntity>().FirstOrDefaultAsync(e => e.Id == id);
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
        return await _database.Database.Table<CalendarEventEntity>().Where(e => !e.IsDeleted).CountAsync();
    }

    public async Task<bool> ExistsAsync(string id)
    {
        return await _database.Database.Table<CalendarEventEntity>().FirstOrDefaultAsync(e => e.Id == id) != null;
    }

    public async Task<IEnumerable<CalendarEvent>> GetByDateAsync(DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = date.Date.AddDays(1).AddTicks(-1);

        var entities = await _database.Database.Table<CalendarEventEntity>()
            .Where(e => !e.IsDeleted)
            .ToListAsync();

        return entities
            .Select(MapToModel)
            .Where(e => e.OccursOn(date));
    }

    public async Task<IEnumerable<CalendarEvent>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        var entities = await _database.Database.Table<CalendarEventEntity>()
            .Where(e => !e.IsDeleted &&
                       ((e.StartDateTime >= start && e.StartDateTime <= end) ||
                        (e.EndDateTime >= start && e.EndDateTime <= end) ||
                        (e.StartDateTime <= start && e.EndDateTime >= end)))
            .ToListAsync();

        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<CalendarEvent>> GetByProjectAsync(string projectId)
    {
        var entities = await _database.Database.Table<CalendarEventEntity>()
            .Where(e => !e.IsDeleted && e.ProjectId == projectId)
            .ToListAsync();

        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<CalendarEvent>> GetUpcomingAsync(int days = 7)
    {
        var now = DateTime.Now;
        var endDate = now.AddDays(days);

        var entities = await _database.Database.Table<CalendarEventEntity>()
            .Where(e => !e.IsDeleted && e.StartDateTime >= now && e.StartDateTime <= endDate)
            .OrderBy(e => e.StartDateTime)
            .ToListAsync();

        return entities.Select(MapToModel);
    }

    #region Mapping

    private static CalendarEvent MapToModel(CalendarEventEntity entity)
    {
        return new CalendarEvent
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            StartDateTime = entity.StartDateTime,
            EndDateTime = entity.EndDateTime,
            IsAllDay = entity.IsAllDay,
            Color = entity.Color,
            Location = entity.Location,
            LinkedTaskId = entity.LinkedTaskId,
            LinkedNoteIds = DeserializeStringList(entity.LinkedNoteIds),
            ProjectId = entity.ProjectId,
            Recurrence = (RecurrenceType)entity.Recurrence,
            RecurrencePattern = entity.RecurrencePattern,
            RecurrenceEndDate = entity.RecurrenceEndDate,
            ReminderTimes = DeserializeDateTimeList(entity.ReminderTimes),
            IsCompleted = entity.IsCompleted,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            IsDeleted = entity.IsDeleted,
            DeletedAt = entity.DeletedAt
        };
    }

    private static CalendarEventEntity MapToEntity(CalendarEvent model)
    {
        return new CalendarEventEntity
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            StartDateTime = model.StartDateTime,
            EndDateTime = model.EndDateTime,
            IsAllDay = model.IsAllDay,
            Color = model.Color,
            Location = model.Location,
            LinkedTaskId = model.LinkedTaskId,
            LinkedNoteIds = SerializeStringList(model.LinkedNoteIds),
            ProjectId = model.ProjectId,
            Recurrence = (int)model.Recurrence,
            RecurrencePattern = model.RecurrencePattern,
            RecurrenceEndDate = model.RecurrenceEndDate,
            ReminderTimes = SerializeDateTimeList(model.ReminderTimes),
            IsCompleted = model.IsCompleted,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            IsDeleted = model.IsDeleted,
            DeletedAt = model.DeletedAt
        };
    }

    private static string SerializeDateTimeList(List<DateTime> list) =>
        list.Count == 0 ? string.Empty : JsonSerializer.Serialize(list);

    private static List<DateTime> DeserializeDateTimeList(string json) =>
        string.IsNullOrEmpty(json) ? new List<DateTime>() : JsonSerializer.Deserialize<List<DateTime>>(json) ?? new List<DateTime>();

    private static string SerializeStringList(List<string> list) =>
        list.Count == 0 ? string.Empty : JsonSerializer.Serialize(list);

    private static List<string> DeserializeStringList(string json) =>
        string.IsNullOrEmpty(json) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();

    #endregion
}
