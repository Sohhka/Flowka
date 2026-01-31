using CommunityToolkit.Mvvm.ComponentModel;

namespace Flowka.Core.Models;

/// <summary>
/// Modèle de projet pour regrouper tâches et notes
/// </summary>
public partial class Project : BaseEntity
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string? _description;

    [ObservableProperty]
    private string _color = "#6C4BF4";

    [ObservableProperty]
    private string? _icon;

    [ObservableProperty]
    private DateTime? _startDate;

    [ObservableProperty]
    private DateTime? _dueDate;

    [ObservableProperty]
    private bool _isArchived;

    [ObservableProperty]
    private bool _isFavorite;

    [ObservableProperty]
    private List<string> _taskIds = new();

    [ObservableProperty]
    private List<string> _noteIds = new();

    [ObservableProperty]
    private string? _kanbanBoardId;

    [ObservableProperty]
    private int _order;

    /// <summary>
    /// Nombre total de tâches
    /// </summary>
    public int TotalTasks => TaskIds.Count;

    /// <summary>
    /// Calcule le pourcentage d'avancement
    /// </summary>
    public int CalculateProgress(IEnumerable<FlowkaTask> tasks)
    {
        var projectTasks = tasks.Where(t => TaskIds.Contains(t.Id)).ToList();
        if (projectTasks.Count == 0)
            return 0;

        var completedTasks = projectTasks.Count(t => t.Status == Constants.FlowkaTaskStatus.Done);
        return (int)Math.Round((double)completedTasks / projectTasks.Count * 100);
    }

    /// <summary>
    /// Archive le projet
    /// </summary>
    public void Archive()
    {
        IsArchived = true;
        MarkAsModified();
    }

    /// <summary>
    /// Désarchive le projet
    /// </summary>
    public void Unarchive()
    {
        IsArchived = false;
        MarkAsModified();
    }
}
