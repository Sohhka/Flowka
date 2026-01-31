using System.Text.Json;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;
using Flowka.Data.Context;

namespace Flowka.Data.Repositories;

/// <summary>
/// Repository pour les tableaux Kanban
/// </summary>
public class KanbanRepository : IKanbanRepository
{
    private readonly FlowkaDatabase _database;

    public KanbanRepository(FlowkaDatabase database)
    {
        _database = database;
    }

    public async Task<KanbanBoard?> GetByIdAsync(string id)
    {
        var entity = await _database.Database.Table<KanbanBoardEntity>()
            .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);

        if (entity == null)
            return null;

        var board = MapToModel(entity);
        board.Columns = (await GetColumnsForBoardAsync(id)).ToList();
        return board;
    }

    public async Task<IEnumerable<KanbanBoard>> GetAllAsync()
    {
        var entities = await _database.Database.Table<KanbanBoardEntity>().ToListAsync();
        var boards = new List<KanbanBoard>();

        foreach (var entity in entities)
        {
            var board = MapToModel(entity);
            board.Columns = (await GetColumnsForBoardAsync(entity.Id)).ToList();
            boards.Add(board);
        }

        return boards;
    }

    public async Task<IEnumerable<KanbanBoard>> GetAllActiveAsync()
    {
        var entities = await _database.Database.Table<KanbanBoardEntity>()
            .Where(b => !b.IsDeleted)
            .ToListAsync();

        var boards = new List<KanbanBoard>();
        foreach (var entity in entities)
        {
            var board = MapToModel(entity);
            board.Columns = (await GetColumnsForBoardAsync(entity.Id)).ToList();
            boards.Add(board);
        }

        return boards;
    }

    public async Task<KanbanBoard> AddAsync(KanbanBoard entity)
    {
        var dbEntity = MapToEntity(entity);
        await _database.Database.InsertAsync(dbEntity);

        // Insérer les colonnes
        foreach (var column in entity.Columns)
        {
            column.BoardId = entity.Id;
            await _database.Database.InsertAsync(MapColumnToEntity(column));
        }

        return entity;
    }

    public async Task<KanbanBoard> UpdateAsync(KanbanBoard entity)
    {
        entity.MarkAsModified();
        var dbEntity = MapToEntity(entity);
        await _database.Database.UpdateAsync(dbEntity);

        // Synchroniser les colonnes
        var existingColumnIds = (await _database.Database.Table<KanbanColumnEntity>()
            .Where(c => c.BoardId == entity.Id)
            .ToListAsync())
            .Select(c => c.Id)
            .ToHashSet();

        foreach (var column in entity.Columns)
        {
            column.BoardId = entity.Id;
            if (existingColumnIds.Contains(column.Id))
            {
                await _database.Database.UpdateAsync(MapColumnToEntity(column));
            }
            else
            {
                await _database.Database.InsertAsync(MapColumnToEntity(column));
            }
        }

        return entity;
    }

    public async Task DeleteAsync(string id)
    {
        // Supprimer les colonnes
        var columns = await _database.Database.Table<KanbanColumnEntity>()
            .Where(c => c.BoardId == id)
            .ToListAsync();

        foreach (var column in columns)
        {
            await _database.Database.DeleteAsync(column);
        }

        await _database.Database.DeleteAsync<KanbanBoardEntity>(id);
    }

    public async Task SoftDeleteAsync(string id)
    {
        var entity = await _database.Database.Table<KanbanBoardEntity>().FirstOrDefaultAsync(b => b.Id == id);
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
        var entity = await _database.Database.Table<KanbanBoardEntity>().FirstOrDefaultAsync(b => b.Id == id);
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
        return await _database.Database.Table<KanbanBoardEntity>().Where(b => !b.IsDeleted).CountAsync();
    }

    public async Task<bool> ExistsAsync(string id)
    {
        return await _database.Database.Table<KanbanBoardEntity>().FirstOrDefaultAsync(b => b.Id == id) != null;
    }

    public async Task<KanbanBoard?> GetDefaultBoardAsync()
    {
        var entity = await _database.Database.Table<KanbanBoardEntity>()
            .FirstOrDefaultAsync(b => !b.IsDeleted && b.IsDefault);

        if (entity == null)
            return null;

        var board = MapToModel(entity);
        board.Columns = (await GetColumnsForBoardAsync(entity.Id)).ToList();
        return board;
    }

    public async Task<IEnumerable<KanbanBoard>> GetByProjectAsync(string projectId)
    {
        var entities = await _database.Database.Table<KanbanBoardEntity>()
            .Where(b => !b.IsDeleted && b.ProjectId == projectId)
            .ToListAsync();

        var boards = new List<KanbanBoard>();
        foreach (var entity in entities)
        {
            var board = MapToModel(entity);
            board.Columns = (await GetColumnsForBoardAsync(entity.Id)).ToList();
            boards.Add(board);
        }

        return boards;
    }

    public async Task<KanbanColumn?> GetColumnByIdAsync(string columnId)
    {
        var entity = await _database.Database.Table<KanbanColumnEntity>()
            .FirstOrDefaultAsync(c => c.Id == columnId && !c.IsDeleted);

        return entity != null ? MapColumnToModel(entity) : null;
    }

    public async Task UpdateColumnAsync(KanbanColumn column)
    {
        column.MarkAsModified();
        var entity = MapColumnToEntity(column);
        await _database.Database.UpdateAsync(entity);
    }

    private async Task<IEnumerable<KanbanColumn>> GetColumnsForBoardAsync(string boardId)
    {
        var entities = await _database.Database.Table<KanbanColumnEntity>()
            .Where(c => c.BoardId == boardId && !c.IsDeleted)
            .OrderBy(c => c.Order)
            .ToListAsync();

        return entities.Select(MapColumnToModel);
    }

    #region Mapping

    private static KanbanBoard MapToModel(KanbanBoardEntity entity)
    {
        return new KanbanBoard
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            ProjectId = entity.ProjectId,
            IsDefault = entity.IsDefault,
            Color = entity.Color,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            IsDeleted = entity.IsDeleted,
            DeletedAt = entity.DeletedAt
        };
    }

    private static KanbanBoardEntity MapToEntity(KanbanBoard model)
    {
        return new KanbanBoardEntity
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            ProjectId = model.ProjectId,
            IsDefault = model.IsDefault,
            Color = model.Color,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            IsDeleted = model.IsDeleted,
            DeletedAt = model.DeletedAt
        };
    }

    private static KanbanColumn MapColumnToModel(KanbanColumnEntity entity)
    {
        return new KanbanColumn
        {
            Id = entity.Id,
            Name = entity.Name,
            BoardId = entity.BoardId,
            Order = entity.Order,
            Color = entity.Color,
            WipLimit = entity.WipLimit,
            TaskIds = DeserializeList(entity.TaskIds),
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            IsDeleted = entity.IsDeleted,
            DeletedAt = entity.DeletedAt
        };
    }

    private static KanbanColumnEntity MapColumnToEntity(KanbanColumn model)
    {
        return new KanbanColumnEntity
        {
            Id = model.Id,
            Name = model.Name,
            BoardId = model.BoardId,
            Order = model.Order,
            Color = model.Color,
            WipLimit = model.WipLimit,
            TaskIds = SerializeList(model.TaskIds),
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
