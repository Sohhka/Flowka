using System.Collections.ObjectModel;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Flowka.App.Extensions;
using Flowka.Core.Constants;
using Flowka.Core.Events;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.ViewModels;

/// <summary>
/// ViewModel pour la vue Kanban
/// </summary>
public partial class KanbanViewModel : BaseViewModel
{
    private readonly ITaskRepository _taskRepository;
    private readonly IKanbanRepository _kanbanRepository;
    private readonly IImageService _imageService;

    [ObservableProperty]
    private KanbanBoard? _currentBoard;

    [ObservableProperty]
    private ObservableCollection<KanbanColumnViewModel> _columns = new();

    [ObservableProperty]
    private FlowkaTask? _selectedTask;

    [ObservableProperty]
    private FlowkaTask? _draggedTask;

    [ObservableProperty]
    private bool _isEditingBoard;

    public KanbanViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        ITaskRepository taskRepository,
        IKanbanRepository kanbanRepository,
        IImageService imageService)
        : base(navigationService, dialogService)
    {
        _taskRepository = taskRepository;
        _kanbanRepository = kanbanRepository;
        _imageService = imageService;
        Title = Localize.Get("Kanban_Title");

        WeakReferenceMessenger.Default.Register<TaskCreatedMessage>(this, async (r, m) => await RefreshAsync());
        WeakReferenceMessenger.Default.Register<TaskDeletedMessage>(this, async (r, m) => await RefreshAsync());
        WeakReferenceMessenger.Default.Register<TaskUpdatedMessage>(this, async (r, m) => await OnTaskUpdatedAsync(m.Value));
    }

    private async Task OnTaskUpdatedAsync(FlowkaTask updatedTask)
    {
        // Trouver la colonne actuelle de la tâche
        var currentColumn = Columns.FirstOrDefault(c => c.Tasks.Any(t => t.Id == updatedTask.Id));
        if (currentColumn == null) return;

        // Déterminer la colonne cible basée sur le statut
        var targetColumnOrder = updatedTask.Status switch
        {
            FlowkaTaskStatus.Todo => 0,
            FlowkaTaskStatus.InProgress => 1,
            FlowkaTaskStatus.InReview => 2,
            FlowkaTaskStatus.Done => 3,
            _ => 0
        };

        var targetColumn = Columns.FirstOrDefault(c => c.Column.Order == targetColumnOrder);
        if (targetColumn == null || targetColumn == currentColumn) return;

        // Déplacer la tâche
        var taskInList = currentColumn.Tasks.FirstOrDefault(t => t.Id == updatedTask.Id);
        if (taskInList != null)
        {
            currentColumn.Tasks.Remove(taskInList);
            targetColumn.Tasks.Add(updatedTask);
            updatedTask.KanbanColumnId = targetColumn.Column.Id;
            await _taskRepository.UpdateKanbanPositionAsync(updatedTask.Id, targetColumn.Column.Id, targetColumn.Tasks.Count - 1);
        }
    }

    public override async Task InitializeAsync()
    {
        await LoadDataAsync();
    }

    protected override async Task LoadDataAsync()
    {
        await ExecuteAsync(async () =>
        {
            // Charger ou créer le tableau par défaut
            CurrentBoard = await _kanbanRepository.GetDefaultBoardAsync();
            if (CurrentBoard == null)
            {
                CurrentBoard = KanbanBoard.CreateDefault();
                await _kanbanRepository.AddAsync(CurrentBoard);
            }

            // Charger les colonnes avec leurs tâches
            var columnViewModels = new List<KanbanColumnViewModel>();
            foreach (var column in CurrentBoard.Columns.OrderBy(c => c.Order))
            {
                var tasks = await _taskRepository.GetByKanbanColumnAsync(column.Id);

                // Charger la première image pour les tâches avec images
                foreach (var task in tasks.Where(t => t.HasImages))
                {
                    try
                    {
                        var images = await _imageService.GetImagesForTaskAsync(task.Id);
                        var firstImage = images.FirstOrDefault();
                        if (firstImage != null)
                        {
                            task.FirstImagePath = firstImage.FilePath;
                        }
                    }
                    catch { }
                }

                var columnVm = new KanbanColumnViewModel(column, new ObservableCollection<FlowkaTask>(tasks));
                columnViewModels.Add(columnVm);
            }

            Columns = new ObservableCollection<KanbanColumnViewModel>(columnViewModels);
        });
    }

    [RelayCommand]
    private void StartDrag(FlowkaTask? task)
    {
        DraggedTask = task;
    }

    [RelayCommand]
    private void DragOverColumn(KanbanColumnViewModel? column)
    {
        // Visual feedback could be added here (highlight column)
    }

    [RelayCommand]
    private async Task DropOnColumnAsync(KanbanColumnViewModel? targetColumn)
    {
        if (DraggedTask == null || targetColumn == null)
            return;

        var sourceColumn = Columns.FirstOrDefault(c => c.Tasks.Contains(DraggedTask));
        if (sourceColumn == null || sourceColumn == targetColumn)
        {
            DraggedTask = null;
            return;
        }

        // Move task via existing logic
        await MoveTaskAsync(new MoveTaskRequest
        {
            Task = DraggedTask,
            TargetColumn = targetColumn,
            TargetIndex = targetColumn.Tasks.Count
        });

        DraggedTask = null;
    }

    [RelayCommand]
    private async Task CreateTaskAsync(KanbanColumnViewModel? column)
    {
        var targetColumn = column ?? Columns.FirstOrDefault();
        if (targetColumn == null)
            return;

        await NavigationService.NavigateToAsync("task/new", new Dictionary<string, object>
        {
            { "kanbanColumnId", targetColumn.Column.Id }
        });
    }

    [RelayCommand]
    private async Task MoveTaskAsync(MoveTaskRequest request)
    {
        if (request.Task == null || request.TargetColumn == null)
            return;

        var sourceColumn = Columns.FirstOrDefault(c => c.Tasks.Contains(request.Task));
        if (sourceColumn == null)
            return;

        // Retirer de la colonne source
        sourceColumn.Tasks.Remove(request.Task);
        sourceColumn.Column.RemoveTask(request.Task.Id);

        // Ajouter à la colonne cible
        var targetIndex = Math.Min(request.TargetIndex, request.TargetColumn.Tasks.Count);
        request.TargetColumn.Tasks.Insert(targetIndex, request.Task);
        request.TargetColumn.Column.AddTask(request.Task.Id, targetIndex);

        // Mettre à jour la tâche
        request.Task.KanbanColumnId = request.TargetColumn.Column.Id;
        request.Task.KanbanOrder = targetIndex;
        request.Task.Status = GetStatusForColumn(request.TargetColumn.Column);

        await _taskRepository.UpdateKanbanPositionAsync(
            request.Task.Id,
            request.TargetColumn.Column.Id,
            targetIndex);

        // Réordonner les tâches dans les deux colonnes
        await ReorderColumnTasksAsync(sourceColumn);
        await ReorderColumnTasksAsync(request.TargetColumn);

        WeakReferenceMessenger.Default.Send(new TaskMovedInKanbanMessage(
            request.Task.Id,
            sourceColumn.Column.Id,
            request.TargetColumn.Column.Id,
            targetIndex));
    }

    private async Task ReorderColumnTasksAsync(KanbanColumnViewModel column)
    {
        for (int i = 0; i < column.Tasks.Count; i++)
        {
            var task = column.Tasks[i];
            if (task.KanbanOrder != i)
            {
                task.KanbanOrder = i;
                await _taskRepository.UpdateKanbanPositionAsync(task.Id, column.Column.Id, i);
            }
        }
    }

    [RelayCommand]
    private async Task ShowTaskSummaryAsync(FlowkaTask task)
    {
        var popup = new Views.Popups.FlowkaTaskSummaryPopup(task);
        await Application.Current!.MainPage!.ShowPopupAsync(popup);
    }

    [RelayCommand]
    private async Task OpenTaskAsync(FlowkaTask task)
    {
        SelectedTask = task;
        await NavigationService.NavigateToAsync("task/detail", new Dictionary<string, object>
        {
            { "taskId", task.Id }
        });
    }

    [RelayCommand]
    private async Task DeleteTaskAsync(FlowkaTask task)
    {
        var confirm = await DialogService.ShowConfirmationAsync(
            Localize.Get("Task_DeleteTitle"),
            Localize.Get("Task_DeleteConfirmMsg", task.Title));

        if (!confirm)
            return;

        var column = Columns.FirstOrDefault(c => c.Tasks.Contains(task));
        if (column != null)
        {
            column.Tasks.Remove(task);
            column.Column.RemoveTask(task.Id);
        }

        await _taskRepository.SoftDeleteAsync(task.Id);
        WeakReferenceMessenger.Default.Send(new TaskDeletedMessage(task.Id));
    }

    [RelayCommand]
    private async Task AddColumnAsync()
    {
        var name = await DialogService.ShowPromptAsync(Localize.Get("Kanban_NewColumn"), Localize.Get("Kanban_ColumnName"));
        if (string.IsNullOrWhiteSpace(name) || CurrentBoard == null)
            return;

        var column = CurrentBoard.AddColumn(name);
        await _kanbanRepository.UpdateAsync(CurrentBoard);

        Columns.Add(new KanbanColumnViewModel(column, new ObservableCollection<FlowkaTask>()));
    }

    [RelayCommand]
    private async Task ShowColumnMenuAsync(KanbanColumnViewModel columnVm)
    {
        var renameOption = Localize.Get("Kanban_Rename");
        var colorOption = Localize.Get("Kanban_ChangeColor");
        var deleteOption = Localize.Get("Delete");
        var options = new[] { renameOption, colorOption, deleteOption };
        var popup = new Views.Popups.FlowkaActionSheetPopup(columnVm.Column.Name, options);
        var result = await Application.Current!.MainPage!.ShowPopupAsync(popup);

        var selected = result as string;
        if (selected == renameOption)
            await RenameColumnAsync(columnVm);
        else if (selected == colorOption)
            await ChangeColumnColorAsync(columnVm);
        else if (selected == deleteOption)
            await DeleteColumnAsync(columnVm);
    }

    [RelayCommand]
    private async Task RenameColumnAsync(KanbanColumnViewModel columnVm)
    {
        var newName = await DialogService.ShowPromptAsync(
            Localize.Get("Kanban_RenameColumn"),
            Localize.Get("Kanban_NewName"),
            initialValue: columnVm.Column.Name);

        if (string.IsNullOrWhiteSpace(newName) || newName == columnVm.Column.Name)
            return;

        columnVm.Column.Name = newName;
        await _kanbanRepository.UpdateColumnAsync(columnVm.Column);
    }

    [RelayCommand]
    private async Task ChangeColumnColorAsync(KanbanColumnViewModel columnVm)
    {
        var colors = new[]
        {
            (Localize.Get("Color_Violet"), "#6C4BF4"),
            (Localize.Get("Color_LightViolet"), "#C77DFF"),
            (Localize.Get("Color_Yellow"), "#FBBF24"),
            (Localize.Get("Color_Green"), "#4ADE80"),
            (Localize.Get("Color_Blue"), "#60A5FA"),
            (Localize.Get("Color_Pink"), "#F472B6"),
            (Localize.Get("Color_Orange"), "#FB923C"),
            (Localize.Get("Color_Red"), "#F87171"),
            (Localize.Get("Color_Cyan"), "#22D3EE"),
            (Localize.Get("Color_Indigo"), "#818CF8")
        };

        var colorNames = colors.Select(c => c.Item1).ToArray();
        var popup = new Views.Popups.FlowkaActionSheetPopup(Localize.Get("Kanban_ChooseColor"), colorNames);
        var result = await Application.Current!.MainPage!.ShowPopupAsync(popup);
        var selected = result as string;

        if (string.IsNullOrEmpty(selected))
            return;

        var colorHex = colors.FirstOrDefault(c => c.Item1 == selected).Item2;
        if (!string.IsNullOrEmpty(colorHex))
        {
            columnVm.Column.Color = colorHex;
            await _kanbanRepository.UpdateColumnAsync(columnVm.Column);
            // Force UI refresh
            OnPropertyChanged(nameof(Columns));
        }
    }

    [RelayCommand]
    private async Task DeleteColumnAsync(KanbanColumnViewModel columnVm)
    {
        if (columnVm.Tasks.Count > 0)
        {
            await DialogService.ShowAlertAsync(
                Localize.Get("Kanban_CannotDelete"),
                Localize.Get("Kanban_ColumnHasTasks"));
            return;
        }

        var confirm = await DialogService.ShowConfirmationAsync(
            Localize.Get("Kanban_DeleteColumn"),
            Localize.Get("Kanban_DeleteColumnConfirmMsg", columnVm.Column.Name));

        if (!confirm || CurrentBoard == null)
            return;

        CurrentBoard.Columns.Remove(columnVm.Column);
        Columns.Remove(columnVm);
        await _kanbanRepository.UpdateAsync(CurrentBoard);
    }

    [RelayCommand]
    private async Task MoveColumnLeftAsync(KanbanColumnViewModel columnVm)
    {
        var index = Columns.IndexOf(columnVm);
        if (index <= 0 || CurrentBoard == null) return;

        // Swap orders
        var previousColumn = Columns[index - 1];
        var tempOrder = columnVm.Column.Order;
        columnVm.Column.Order = previousColumn.Column.Order;
        previousColumn.Column.Order = tempOrder;

        // Reorder in collection
        Columns.Move(index, index - 1);

        await _kanbanRepository.UpdateAsync(CurrentBoard);
    }

    [RelayCommand]
    private async Task MoveColumnRightAsync(KanbanColumnViewModel columnVm)
    {
        var index = Columns.IndexOf(columnVm);
        if (index < 0 || index >= Columns.Count - 1 || CurrentBoard == null) return;

        // Swap orders
        var nextColumn = Columns[index + 1];
        var tempOrder = columnVm.Column.Order;
        columnVm.Column.Order = nextColumn.Column.Order;
        nextColumn.Column.Order = tempOrder;

        // Reorder in collection
        Columns.Move(index, index + 1);

        await _kanbanRepository.UpdateAsync(CurrentBoard);
    }

    private static FlowkaTaskStatus GetStatusForColumn(KanbanColumn column)
    {
        return column.Order switch
        {
            0 => FlowkaTaskStatus.Todo,
            1 => FlowkaTaskStatus.InProgress,
            2 => FlowkaTaskStatus.InReview,
            _ => FlowkaTaskStatus.Done
        };
    }
}

/// <summary>
/// ViewModel pour une colonne Kanban
/// </summary>
public partial class KanbanColumnViewModel : ObservableObject
{
    [ObservableProperty]
    private KanbanColumn _column;

    [ObservableProperty]
    private ObservableCollection<FlowkaTask> _tasks;

    public int TaskCount => Tasks.Count;
    public bool IsAtWipLimit => Column.IsAtWipLimit;

    public KanbanColumnViewModel(KanbanColumn column, ObservableCollection<FlowkaTask> tasks)
    {
        _column = column;
        _tasks = tasks;
        tasks.CollectionChanged += (s, e) => OnPropertyChanged(nameof(TaskCount));
    }
}

/// <summary>
/// Requête de déplacement d'une tâche
/// </summary>
public class MoveTaskRequest
{
    public FlowkaTask? Task { get; set; }
    public KanbanColumnViewModel? TargetColumn { get; set; }
    public int TargetIndex { get; set; }
}
