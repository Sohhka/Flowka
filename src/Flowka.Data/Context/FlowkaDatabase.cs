using SQLite;
using Flowka.Core.Constants;

namespace Flowka.Data.Context;

/// <summary>
/// Contexte de base de données SQLite pour Flowka
/// </summary>
public class FlowkaDatabase
{
    private SQLiteAsyncConnection? _database;
    private readonly string _databasePath;

    public FlowkaDatabase(string databasePath)
    {
        _databasePath = databasePath;
    }

    public SQLiteAsyncConnection Database => _database
        ?? throw new InvalidOperationException("Database not initialized. Call InitializeAsync first.");

    /// <summary>
    /// Initialise la base de données et crée les tables
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_database != null)
            return;

        _database = new SQLiteAsyncConnection(_databasePath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

        // Création des tables
        await _database.CreateTableAsync<TaskEntity>();
        await _database.CreateTableAsync<NoteEntity>();
        await _database.CreateTableAsync<ProjectEntity>();
        await _database.CreateTableAsync<KanbanBoardEntity>();
        await _database.CreateTableAsync<KanbanColumnEntity>();
        await _database.CreateTableAsync<CalendarEventEntity>();
        await _database.CreateTableAsync<NoteFolderEntity>();
        await _database.CreateTableAsync<SettingsEntity>();
        await _database.CreateTableAsync<ReminderEntity>();
        await _database.CreateTableAsync<ImageAttachmentEntity>();
    }

    /// <summary>
    /// Ferme la connexion à la base de données
    /// </summary>
    public async Task CloseAsync()
    {
        if (_database != null)
        {
            await _database.CloseAsync();
            _database = null;
        }
    }
}

#region Entités SQLite

[Table("Tasks")]
public class TaskEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Priority { get; set; }
    public int Status { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public long? EstimatedDurationTicks { get; set; }
    public long ActualDurationTicks { get; set; }
    public string? KanbanColumnId { get; set; }
    public int KanbanOrder { get; set; }
    public string? ProjectId { get; set; }
    public string? ParentTaskId { get; set; }
    public int Recurrence { get; set; }
    public string? RecurrencePattern { get; set; }
    public string Tags { get; set; } = string.Empty; // JSON array
    public string? Color { get; set; }
    public string LinkedNoteIds { get; set; } = string.Empty; // JSON array
    public string LinkedCalendarEventIds { get; set; } = string.Empty; // JSON array
    public string SubtaskIds { get; set; } = string.Empty; // JSON array
    public int CompletionPercentage { get; set; }
    public string ReminderIds { get; set; } = string.Empty; // JSON array
    public string ImageIds { get; set; } = string.Empty; // JSON array
    public string ReminderTimes { get; set; } = string.Empty; // JSON array
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}

[Table("Notes")]
public class NoteEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? ProjectId { get; set; }
    public string Tags { get; set; } = string.Empty;
    public string? Color { get; set; }
    public bool IsPinned { get; set; }
    public bool IsFavorite { get; set; }
    public string LinkedTaskIds { get; set; } = string.Empty;
    public string LinkedCalendarEventIds { get; set; } = string.Empty;
    public string? FolderId { get; set; }
    public int WordCount { get; set; }
    public int CharacterCount { get; set; }
    public string ImageIds { get; set; } = string.Empty; // JSON array
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}

[Table("Projects")]
public class ProjectEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Color { get; set; } = FlowkaColors.Primary500;
    public string? Icon { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsArchived { get; set; }
    public bool IsFavorite { get; set; }
    public string TaskIds { get; set; } = string.Empty;
    public string NoteIds { get; set; } = string.Empty;
    public string? KanbanBoardId { get; set; }
    public int Order { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}

[Table("KanbanBoards")]
public class KanbanBoardEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ProjectId { get; set; }
    public bool IsDefault { get; set; }
    public string? Color { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}

[Table("KanbanColumns")]
public class KanbanColumnEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? BoardId { get; set; }
    public int Order { get; set; }
    public string? Color { get; set; }
    public int? WipLimit { get; set; }
    public string TaskIds { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}

[Table("CalendarEvents")]
public class CalendarEventEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public bool IsAllDay { get; set; }
    public string Color { get; set; } = FlowkaColors.Primary500;
    public string? Location { get; set; }
    public string? LinkedTaskId { get; set; }
    public string LinkedNoteIds { get; set; } = string.Empty;
    public string? ProjectId { get; set; }
    public int Recurrence { get; set; }
    public string? RecurrencePattern { get; set; }
    public DateTime? RecurrenceEndDate { get; set; }
    public string ReminderTimes { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}

[Table("NoteFolders")]
public class NoteFolderEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ParentFolderId { get; set; }
    public string Color { get; set; } = FlowkaColors.Primary500;
    public string? Icon { get; set; }
    public int Order { get; set; }
    public string NoteIds { get; set; } = string.Empty;
    public string ChildFolderIds { get; set; } = string.Empty;
    public bool IsExpanded { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}

[Table("Settings")]
public class SettingsEntity
{
    [PrimaryKey]
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}

[Table("Reminders")]
public class ReminderEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ReminderDateTime { get; set; }
    public int Type { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? LinkedTaskId { get; set; }
    public string? LinkedEventId { get; set; }
    public int Repeat { get; set; }
    public DateTime? RepeatEndDate { get; set; }
    public bool IsSnoozed { get; set; }
    public DateTime? SnoozedUntil { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}

[Table("ImageAttachments")]
public class ImageAttachmentEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string? ThumbnailPath { get; set; }
    public long FileSize { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public string MimeType { get; set; } = "image/jpeg";
    public string? Caption { get; set; }
    public string? ParentNoteId { get; set; }
    public string? ParentTaskId { get; set; }
    public int OrderIndex { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}

#endregion
