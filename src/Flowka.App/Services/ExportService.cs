using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.Services;

/// <summary>
/// Service d'exportation et d'importation des données utilisateur
/// </summary>
public class ExportService : IExportService
{
    private readonly ITaskRepository _taskRepository;
    private readonly INoteRepository _noteRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly ICalendarRepository _calendarRepository;
    private readonly IKanbanRepository _kanbanRepository;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() }
    };

    public ExportService(
        ITaskRepository taskRepository,
        INoteRepository noteRepository,
        IProjectRepository projectRepository,
        ICalendarRepository calendarRepository,
        IKanbanRepository kanbanRepository)
    {
        _taskRepository = taskRepository;
        _noteRepository = noteRepository;
        _projectRepository = projectRepository;
        _calendarRepository = calendarRepository;
        _kanbanRepository = kanbanRepository;
    }

    public async Task<byte[]> ExportToJsonAsync()
    {
        var exportData = new FlowkaExportData
        {
            Version = "1.0",
            ExportedAt = DateTime.UtcNow,
            Tasks = (await _taskRepository.GetAllAsync()).ToList(),
            Notes = (await _noteRepository.GetAllAsync()).ToList(),
            Projects = (await _projectRepository.GetAllAsync()).ToList(),
            CalendarEvents = (await _calendarRepository.GetAllAsync()).ToList(),
            KanbanBoards = (await _kanbanRepository.GetAllAsync()).ToList()
        };

        var json = JsonSerializer.Serialize(exportData, JsonOptions);
        return Encoding.UTF8.GetBytes(json);
    }

    public async Task<byte[]> ExportToCsvAsync()
    {
        var sb = new StringBuilder();

        // Export Tasks
        sb.AppendLine("=== TASKS ===");
        sb.AppendLine("Id,Title,Description,Status,Priority,DueDate,CreatedAt");
        var tasks = await _taskRepository.GetAllAsync();
        foreach (var task in tasks)
        {
            sb.AppendLine($"\"{task.Id}\",\"{EscapeCsv(task.Title)}\",\"{EscapeCsv(task.Description)}\",\"{task.Status}\",\"{task.Priority}\",\"{task.DueDate:yyyy-MM-dd}\",\"{task.CreatedAt:yyyy-MM-dd HH:mm}\"");
        }

        sb.AppendLine();

        // Export Notes
        sb.AppendLine("=== NOTES ===");
        sb.AppendLine("Id,Title,Content,IsPinned,IsFavorite,CreatedAt");
        var notes = await _noteRepository.GetAllAsync();
        foreach (var note in notes)
        {
            sb.AppendLine($"\"{note.Id}\",\"{EscapeCsv(note.Title)}\",\"{EscapeCsv(note.Content)}\",\"{note.IsPinned}\",\"{note.IsFavorite}\",\"{note.CreatedAt:yyyy-MM-dd HH:mm}\"");
        }

        sb.AppendLine();

        // Export Events
        sb.AppendLine("=== EVENTS ===");
        sb.AppendLine("Id,Title,Description,StartDate,EndDate,IsAllDay,CreatedAt");
        var events = await _calendarRepository.GetAllAsync();
        foreach (var evt in events)
        {
            sb.AppendLine($"\"{evt.Id}\",\"{EscapeCsv(evt.Title)}\",\"{EscapeCsv(evt.Description ?? "")}\",\"{evt.StartDateTime:yyyy-MM-dd HH:mm}\",\"{evt.EndDateTime:yyyy-MM-dd HH:mm}\",\"{evt.IsAllDay}\",\"{evt.CreatedAt:yyyy-MM-dd HH:mm}\"");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    public async Task<bool> ImportFromJsonAsync(byte[] data)
    {
        try
        {
            var json = Encoding.UTF8.GetString(data);

            // Use more permissive deserialization options for import
            var importOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Converters = { new JsonStringEnumConverter() },
                // Ignore unknown properties during deserialization
                UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Skip
            };

            var importData = JsonSerializer.Deserialize<FlowkaExportData>(json, importOptions);

            if (importData == null)
                return false;

            // Import Tasks - only import non-deleted tasks
            if (importData.Tasks?.Any() == true)
            {
                foreach (var task in importData.Tasks.Where(t => !t.IsDeleted))
                {
                    task.Id = Guid.NewGuid().ToString(); // New ID to avoid conflicts
                    task.CreatedAt = DateTime.UtcNow;
                    task.UpdatedAt = DateTime.UtcNow;
                    task.IsDeleted = false;
                    task.DeletedAt = null;
                    await _taskRepository.AddAsync(task);
                }
            }

            // Import Notes - only import non-deleted notes
            if (importData.Notes?.Any() == true)
            {
                foreach (var note in importData.Notes.Where(n => !n.IsDeleted))
                {
                    note.Id = Guid.NewGuid().ToString();
                    note.CreatedAt = DateTime.UtcNow;
                    note.UpdatedAt = DateTime.UtcNow;
                    note.IsDeleted = false;
                    note.DeletedAt = null;
                    await _noteRepository.AddAsync(note);
                }
            }

            // Import Projects - only import non-deleted projects
            if (importData.Projects?.Any() == true)
            {
                foreach (var project in importData.Projects.Where(p => !p.IsDeleted))
                {
                    project.Id = Guid.NewGuid().ToString();
                    project.CreatedAt = DateTime.UtcNow;
                    project.UpdatedAt = DateTime.UtcNow;
                    project.IsDeleted = false;
                    project.DeletedAt = null;
                    await _projectRepository.AddAsync(project);
                }
            }

            // Import Calendar Events - only import non-deleted events
            if (importData.CalendarEvents?.Any() == true)
            {
                foreach (var calendarEvent in importData.CalendarEvents.Where(e => !e.IsDeleted))
                {
                    calendarEvent.Id = Guid.NewGuid().ToString();
                    calendarEvent.CreatedAt = DateTime.UtcNow;
                    calendarEvent.UpdatedAt = DateTime.UtcNow;
                    calendarEvent.IsDeleted = false;
                    calendarEvent.DeletedAt = null;
                    await _calendarRepository.AddAsync(calendarEvent);
                }
            }

            // Import Kanban Boards - only import non-deleted boards
            if (importData.KanbanBoards?.Any() == true)
            {
                foreach (var board in importData.KanbanBoards.Where(b => !b.IsDeleted))
                {
                    board.Id = Guid.NewGuid().ToString();
                    board.CreatedAt = DateTime.UtcNow;
                    board.UpdatedAt = DateTime.UtcNow;
                    board.IsDeleted = false;
                    board.DeletedAt = null;
                    await _kanbanRepository.AddAsync(board);
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Import error: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            return false;
        }
    }

    public Task<string> GetExportPathAsync()
    {
        var path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "Flowka",
            "Exports");

        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        return Task.FromResult(path);
    }

    private static string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        return value.Replace("\"", "\"\"").Replace("\n", " ").Replace("\r", " ");
    }
}

/// <summary>
/// Structure des données exportées
/// </summary>
public class FlowkaExportData
{
    public string Version { get; set; } = "1.0";
    public DateTime ExportedAt { get; set; }
    public List<FlowkaTask>? Tasks { get; set; }
    public List<Note>? Notes { get; set; }
    public List<Project>? Projects { get; set; }
    public List<CalendarEvent>? CalendarEvents { get; set; }
    public List<KanbanBoard>? KanbanBoards { get; set; }
}
