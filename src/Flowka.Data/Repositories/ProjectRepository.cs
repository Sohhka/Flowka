using System.Text.Json;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;
using Flowka.Data.Context;

namespace Flowka.Data.Repositories;

/// <summary>
/// Repository pour les projets
/// </summary>
public class ProjectRepository : IProjectRepository
{
    private readonly FlowkaDatabase _database;

    public ProjectRepository(FlowkaDatabase database)
    {
        _database = database;
    }

    public async Task<Project?> GetByIdAsync(string id)
    {
        var entity = await _database.Database.Table<ProjectEntity>()
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        return entity != null ? MapToModel(entity) : null;
    }

    public async Task<IEnumerable<Project>> GetAllAsync()
    {
        var entities = await _database.Database.Table<ProjectEntity>().ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<Project>> GetAllActiveAsync()
    {
        var entities = await _database.Database.Table<ProjectEntity>()
            .Where(p => !p.IsDeleted)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<Project> AddAsync(Project entity)
    {
        var dbEntity = MapToEntity(entity);
        await _database.Database.InsertAsync(dbEntity);
        return entity;
    }

    public async Task<Project> UpdateAsync(Project entity)
    {
        entity.MarkAsModified();
        var dbEntity = MapToEntity(entity);
        await _database.Database.UpdateAsync(dbEntity);
        return entity;
    }

    public async Task DeleteAsync(string id)
    {
        await _database.Database.DeleteAsync<ProjectEntity>(id);
    }

    public async Task SoftDeleteAsync(string id)
    {
        var entity = await _database.Database.Table<ProjectEntity>().FirstOrDefaultAsync(p => p.Id == id);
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
        var entity = await _database.Database.Table<ProjectEntity>().FirstOrDefaultAsync(p => p.Id == id);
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
        return await _database.Database.Table<ProjectEntity>().Where(p => !p.IsDeleted).CountAsync();
    }

    public async Task<bool> ExistsAsync(string id)
    {
        return await _database.Database.Table<ProjectEntity>().FirstOrDefaultAsync(p => p.Id == id) != null;
    }

    public async Task<IEnumerable<Project>> GetActiveAsync()
    {
        var entities = await _database.Database.Table<ProjectEntity>()
            .Where(p => !p.IsDeleted && !p.IsArchived)
            .OrderBy(p => p.Order)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<Project>> GetArchivedAsync()
    {
        var entities = await _database.Database.Table<ProjectEntity>()
            .Where(p => !p.IsDeleted && p.IsArchived)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<Project>> GetFavoritesAsync()
    {
        var entities = await _database.Database.Table<ProjectEntity>()
            .Where(p => !p.IsDeleted && p.IsFavorite)
            .ToListAsync();
        return entities.Select(MapToModel);
    }

    #region Mapping

    private static Project MapToModel(ProjectEntity entity)
    {
        return new Project
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Color = entity.Color,
            Icon = entity.Icon,
            StartDate = entity.StartDate,
            DueDate = entity.DueDate,
            IsArchived = entity.IsArchived,
            IsFavorite = entity.IsFavorite,
            TaskIds = DeserializeList(entity.TaskIds),
            NoteIds = DeserializeList(entity.NoteIds),
            KanbanBoardId = entity.KanbanBoardId,
            Order = entity.Order,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            IsDeleted = entity.IsDeleted,
            DeletedAt = entity.DeletedAt
        };
    }

    private static ProjectEntity MapToEntity(Project model)
    {
        return new ProjectEntity
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            Color = model.Color,
            Icon = model.Icon,
            StartDate = model.StartDate,
            DueDate = model.DueDate,
            IsArchived = model.IsArchived,
            IsFavorite = model.IsFavorite,
            TaskIds = SerializeList(model.TaskIds),
            NoteIds = SerializeList(model.NoteIds),
            KanbanBoardId = model.KanbanBoardId,
            Order = model.Order,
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
