using CommunityToolkit.Mvvm.ComponentModel;

namespace Flowka.Core.Models;

/// <summary>
/// Tableau Kanban
/// </summary>
public partial class KanbanBoard : BaseEntity
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string? _description;

    [ObservableProperty]
    private string? _projectId;

    [ObservableProperty]
    private List<KanbanColumn> _columns = new();

    [ObservableProperty]
    private bool _isDefault;

    [ObservableProperty]
    private string? _color;

    /// <summary>
    /// Crée un tableau Kanban par défaut avec les colonnes standard
    /// </summary>
    public static KanbanBoard CreateDefault(string name = "Mon tableau")
    {
        var board = new KanbanBoard
        {
            Name = name,
            IsDefault = true,
            Columns = new List<KanbanColumn>
            {
                new() { Name = "À faire", Order = 0, Color = "#6C4BF4" },
                new() { Name = "En cours", Order = 1, Color = "#C77DFF" },
                new() { Name = "En révision", Order = 2, Color = "#FBBF24" },
                new() { Name = "Terminé", Order = 3, Color = "#4ADE80" }
            }
        };

        // Assigner le board à chaque colonne
        foreach (var column in board.Columns)
        {
            column.BoardId = board.Id;
        }

        return board;
    }

    /// <summary>
    /// Ajoute une nouvelle colonne
    /// </summary>
    public KanbanColumn AddColumn(string name, string? color = null)
    {
        var column = new KanbanColumn
        {
            Name = name,
            BoardId = Id,
            Order = Columns.Count,
            Color = color
        };
        Columns.Add(column);
        MarkAsModified();
        return column;
    }

    /// <summary>
    /// Réordonne les colonnes
    /// </summary>
    public void ReorderColumns(List<string> columnIds)
    {
        for (int i = 0; i < columnIds.Count; i++)
        {
            var column = Columns.FirstOrDefault(c => c.Id == columnIds[i]);
            if (column != null)
            {
                column.Order = i;
            }
        }
        Columns = Columns.OrderBy(c => c.Order).ToList();
        MarkAsModified();
    }
}

/// <summary>
/// Colonne d'un tableau Kanban
/// </summary>
public partial class KanbanColumn : BaseEntity
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string? _boardId;

    [ObservableProperty]
    private int _order;

    [ObservableProperty]
    private string? _color;

    [ObservableProperty]
    private int? _wipLimit; // Work In Progress limit

    [ObservableProperty]
    private List<string> _taskIds = new();

    /// <summary>
    /// Nombre de tâches dans la colonne
    /// </summary>
    public int TaskCount => TaskIds.Count;

    /// <summary>
    /// Vérifie si la limite WIP est atteinte
    /// </summary>
    public bool IsAtWipLimit => WipLimit.HasValue && TaskCount >= WipLimit.Value;

    /// <summary>
    /// Ajoute une tâche à la colonne
    /// </summary>
    public void AddTask(string taskId, int? position = null)
    {
        if (TaskIds.Contains(taskId))
            return;

        if (position.HasValue && position.Value < TaskIds.Count)
        {
            TaskIds.Insert(position.Value, taskId);
        }
        else
        {
            TaskIds.Add(taskId);
        }
        MarkAsModified();
    }

    /// <summary>
    /// Retire une tâche de la colonne
    /// </summary>
    public void RemoveTask(string taskId)
    {
        if (TaskIds.Remove(taskId))
        {
            MarkAsModified();
        }
    }

    /// <summary>
    /// Réordonne les tâches
    /// </summary>
    public void ReorderTasks(List<string> taskIds)
    {
        TaskIds = taskIds;
        MarkAsModified();
    }
}
