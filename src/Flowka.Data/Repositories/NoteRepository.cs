using System.Text.Json;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;
using Flowka.Data.Context;

namespace Flowka.Data.Repositories;

/// <summary>
/// Repository pour les notes
/// </summary>
public class NoteRepository : INoteRepository
{
    private readonly FlowkaDatabase _database;

    public NoteRepository(FlowkaDatabase database)
    {
        _database = database;
    }

    public async Task<Note?> GetByIdAsync(string id)
    {
        var entity = await _database.Database.Table<NoteEntity>()
            .FirstOrDefaultAsync(n => n.Id == id && !n.IsDeleted);
        return entity != null ? MapToModel(entity) : null;
    }

    public async Task<IEnumerable<Note>> GetAllAsync()
    {
        var entities = await _database.Database.Table<NoteEntity>().ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<Note>> GetAllActiveAsync()
    {
        var entities = await _database.Database.Table<NoteEntity>()
            .Where(n => !n.IsDeleted)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<Note> AddAsync(Note entity)
    {
        entity.UpdateContentStats();
        var dbEntity = MapToEntity(entity);
        await _database.Database.InsertAsync(dbEntity);
        return entity;
    }

    public async Task<Note> UpdateAsync(Note entity)
    {
        entity.UpdateContentStats();
        entity.MarkAsModified();
        var dbEntity = MapToEntity(entity);
        await _database.Database.UpdateAsync(dbEntity);
        return entity;
    }

    public async Task DeleteAsync(string id)
    {
        await _database.Database.DeleteAsync<NoteEntity>(id);
    }

    public async Task SoftDeleteAsync(string id)
    {
        var entity = await _database.Database.Table<NoteEntity>().FirstOrDefaultAsync(n => n.Id == id);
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
        var entity = await _database.Database.Table<NoteEntity>().FirstOrDefaultAsync(n => n.Id == id);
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
        return await _database.Database.Table<NoteEntity>().Where(n => !n.IsDeleted).CountAsync();
    }

    public async Task<bool> ExistsAsync(string id)
    {
        return await _database.Database.Table<NoteEntity>().FirstOrDefaultAsync(n => n.Id == id) != null;
    }

    public async Task<IEnumerable<Note>> GetByProjectAsync(string projectId)
    {
        var entities = await _database.Database.Table<NoteEntity>()
            .Where(n => !n.IsDeleted && n.ProjectId == projectId)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<Note>> GetByFolderAsync(string folderId)
    {
        var entities = await _database.Database.Table<NoteEntity>()
            .Where(n => !n.IsDeleted && n.FolderId == folderId)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<Note>> GetPinnedAsync()
    {
        var entities = await _database.Database.Table<NoteEntity>()
            .Where(n => !n.IsDeleted && n.IsPinned)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<Note>> GetFavoritesAsync()
    {
        var entities = await _database.Database.Table<NoteEntity>()
            .Where(n => !n.IsDeleted && n.IsFavorite)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<Note>> SearchAsync(string query)
    {
        var lowerQuery = query.ToLowerInvariant();
        var entities = await _database.Database.Table<NoteEntity>()
            .Where(n => !n.IsDeleted)
            .ToListAsync();
        return entities
            .Where(n => n.Title.ToLowerInvariant().Contains(lowerQuery) ||
                        n.Content.ToLowerInvariant().Contains(lowerQuery))
            .Select(MapToModel);
    }

    public async Task<IEnumerable<Note>> GetRecentAsync(int count)
    {
        var entities = await _database.Database.Table<NoteEntity>()
            .Where(n => !n.IsDeleted)
            .OrderByDescending(n => n.UpdatedAt)
            .Take(count)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<Note>> GetByTagAsync(string tag)
    {
        var entities = await _database.Database.Table<NoteEntity>()
            .Where(n => !n.IsDeleted)
            .ToListAsync();
        return entities
            .Where(n => DeserializeList(n.Tags).Contains(tag))
            .Select(MapToModel);
    }

    #region Mapping

    private static Note MapToModel(NoteEntity entity)
    {
        return new Note
        {
            Id = entity.Id,
            Title = entity.Title,
            Content = entity.Content,
            ProjectId = entity.ProjectId,
            Tags = DeserializeList(entity.Tags),
            Color = entity.Color,
            IsPinned = entity.IsPinned,
            IsFavorite = entity.IsFavorite,
            LinkedTaskIds = DeserializeList(entity.LinkedTaskIds),
            LinkedCalendarEventIds = DeserializeList(entity.LinkedCalendarEventIds),
            FolderId = entity.FolderId,
            WordCount = entity.WordCount,
            CharacterCount = entity.CharacterCount,
            ImageIds = DeserializeList(entity.ImageIds),
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            IsDeleted = entity.IsDeleted,
            DeletedAt = entity.DeletedAt
        };
    }

    private static NoteEntity MapToEntity(Note model)
    {
        return new NoteEntity
        {
            Id = model.Id,
            Title = model.Title,
            Content = model.Content,
            ProjectId = model.ProjectId,
            Tags = SerializeList(model.Tags),
            Color = model.Color,
            IsPinned = model.IsPinned,
            IsFavorite = model.IsFavorite,
            LinkedTaskIds = SerializeList(model.LinkedTaskIds),
            LinkedCalendarEventIds = SerializeList(model.LinkedCalendarEventIds),
            FolderId = model.FolderId,
            WordCount = model.WordCount,
            CharacterCount = model.CharacterCount,
            ImageIds = SerializeList(model.ImageIds),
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

    #endregion
}
