using Flowka.Core.Models;

namespace Flowka.Core.Services.Interfaces;

/// <summary>
/// Interface générique pour les opérations CRUD
/// </summary>
/// <typeparam name="T">Type d'entité</typeparam>
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(string id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> GetAllActiveAsync();
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task DeleteAsync(string id);
    Task SoftDeleteAsync(string id);
    Task RestoreAsync(string id);
    Task<int> CountAsync();
    Task<bool> ExistsAsync(string id);
}

/// <summary>
/// Interface du repository de tâches
/// </summary>
public interface ITaskRepository : IRepository<FlowkaTask>
{
    Task<IEnumerable<FlowkaTask>> GetByStatusAsync(Constants.FlowkaTaskStatus status);
    Task<IEnumerable<FlowkaTask>> GetByProjectAsync(string projectId);
    Task<IEnumerable<FlowkaTask>> GetByKanbanColumnAsync(string columnId);
    Task<IEnumerable<FlowkaTask>> GetOverdueTasksAsync();
    Task<IEnumerable<FlowkaTask>> GetDueSoonTasksAsync(int hoursAhead = 24);
    Task<IEnumerable<FlowkaTask>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task<IEnumerable<FlowkaTask>> SearchAsync(string query);
    Task<IEnumerable<FlowkaTask>> GetByTagAsync(string tag);
    Task UpdateKanbanPositionAsync(string taskId, string columnId, int order);
}

/// <summary>
/// Interface du repository de notes
/// </summary>
public interface INoteRepository : IRepository<Note>
{
    Task<IEnumerable<Note>> GetByProjectAsync(string projectId);
    Task<IEnumerable<Note>> GetByFolderAsync(string folderId);
    Task<IEnumerable<Note>> GetPinnedAsync();
    Task<IEnumerable<Note>> GetFavoritesAsync();
    Task<IEnumerable<Note>> SearchAsync(string query);
    Task<IEnumerable<Note>> GetRecentAsync(int count);
    Task<IEnumerable<Note>> GetByTagAsync(string tag);
}

/// <summary>
/// Interface du repository de projets
/// </summary>
public interface IProjectRepository : IRepository<Project>
{
    Task<IEnumerable<Project>> GetActiveAsync();
    Task<IEnumerable<Project>> GetArchivedAsync();
    Task<IEnumerable<Project>> GetFavoritesAsync();
}

/// <summary>
/// Interface du repository de tableaux Kanban
/// </summary>
public interface IKanbanRepository : IRepository<KanbanBoard>
{
    Task<KanbanBoard?> GetDefaultBoardAsync();
    Task<IEnumerable<KanbanBoard>> GetByProjectAsync(string projectId);
    Task<KanbanColumn?> GetColumnByIdAsync(string columnId);
    Task UpdateColumnAsync(KanbanColumn column);
}

/// <summary>
/// Interface du repository d'événements calendrier
/// </summary>
public interface ICalendarRepository : IRepository<CalendarEvent>
{
    Task<IEnumerable<CalendarEvent>> GetByDateAsync(DateTime date);
    Task<IEnumerable<CalendarEvent>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task<IEnumerable<CalendarEvent>> GetByProjectAsync(string projectId);
    Task<IEnumerable<CalendarEvent>> GetUpcomingAsync(int days = 7);
}
