using System.Collections.ObjectModel;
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
/// Option pour les Picker avec affichage localisé
/// </summary>
public record PickerOption<T>(T Value, string DisplayName)
{
    public override string ToString() => DisplayName;
}

[QueryProperty(nameof(TaskId), "taskId")]
[QueryProperty(nameof(KanbanColumnId), "kanbanColumnId")]
public partial class TaskDetailViewModel : BaseViewModel
{
    private readonly ITaskRepository _taskRepository;
    private readonly ILocalizationService _localizationService;
    private readonly ILinkingService _linkingService;
    private readonly INoteRepository _noteRepository;

    [ObservableProperty]
    private string? _taskId;

    [ObservableProperty]
    private string? _kanbanColumnId;

    [ObservableProperty]
    private FlowkaTask? _task;

    [ObservableProperty]
    private string _taskTitle = string.Empty;

    [ObservableProperty]
    private string _taskDescription = string.Empty;

    [ObservableProperty]
    private PickerOption<TaskPriority>? _selectedPriority;

    [ObservableProperty]
    private PickerOption<FlowkaTaskStatus>? _selectedStatus;

    [ObservableProperty]
    private DateTime? _taskDueDate;

    [ObservableProperty]
    private bool _isNewTask;

    [ObservableProperty]
    private bool _hasChanges;

    [ObservableProperty]
    private ObservableCollection<Note> _linkedNotes = new();

    [ObservableProperty]
    private ObservableCollection<Note> _availableNotes = new();

    public List<PickerOption<TaskPriority>> PriorityOptions { get; }
    public List<PickerOption<FlowkaTaskStatus>> StatusOptions { get; }

    public TaskDetailViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        ITaskRepository taskRepository,
        ILocalizationService localizationService,
        ILinkingService linkingService,
        INoteRepository noteRepository)
        : base(navigationService, dialogService)
    {
        _taskRepository = taskRepository;
        _localizationService = localizationService;
        _linkingService = linkingService;
        _noteRepository = noteRepository;
        Title = Localize.Get("Task_Edit");

        // Initialiser les options avec les traductions
        PriorityOptions = new List<PickerOption<TaskPriority>>
        {
            new(TaskPriority.None, _localizationService.GetString("Task_Priority_None")),
            new(TaskPriority.Low, _localizationService.GetString("Task_Priority_Low")),
            new(TaskPriority.Medium, _localizationService.GetString("Task_Priority_Medium")),
            new(TaskPriority.High, _localizationService.GetString("Task_Priority_High")),
            new(TaskPriority.Critical, _localizationService.GetString("Task_Priority_Critical"))
        };

        StatusOptions = new List<PickerOption<FlowkaTaskStatus>>
        {
            new(FlowkaTaskStatus.Todo, _localizationService.GetString("Task_Status_Todo")),
            new(FlowkaTaskStatus.InProgress, _localizationService.GetString("Task_Status_InProgress")),
            new(FlowkaTaskStatus.Done, _localizationService.GetString("Task_Status_Done")),
            new(FlowkaTaskStatus.Archived, Localize.Get("Task_Status_Archived"))
        };

        // Valeurs par défaut
        SelectedPriority = PriorityOptions[2]; // Medium
        SelectedStatus = StatusOptions[0]; // Todo
    }

    public override async Task InitializeAsync()
    {
        if (string.IsNullOrEmpty(TaskId))
        {
            // Nouvelle tâche
            IsNewTask = true;
            Task = new FlowkaTask();
            Title = Localize.Get("Task_New");

            // If created from Kanban, pre-assign the column
            if (!string.IsNullOrEmpty(KanbanColumnId))
            {
                Task.KanbanColumnId = KanbanColumnId;
            }
        }
        else
        {
            await LoadTaskAsync();
        }
    }

    partial void OnTaskIdChanged(string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            _ = LoadTaskAsync();
        }
    }

    private async Task LoadTaskAsync()
    {
        if (string.IsNullOrEmpty(TaskId))
            return;

        await ExecuteAsync(async () =>
        {
            Task = await _taskRepository.GetByIdAsync(TaskId);
            if (Task != null)
            {
                TaskTitle = Task.Title;
                TaskDescription = Task.Description;
                SelectedPriority = PriorityOptions.FirstOrDefault(p => p.Value == Task.Priority) ?? PriorityOptions[2];
                SelectedStatus = StatusOptions.FirstOrDefault(s => s.Value == Task.Status) ?? StatusOptions[0];
                TaskDueDate = Task.DueDate;
                Title = Task.Title;
                await LoadLinkedNotesAsync();
            }
            HasChanges = false;
        });
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(TaskTitle))
        {
            await DialogService.ShowAlertAsync(Localize.Get("Error"), Localize.Get("Error_RequiredField"));
            return;
        }

        try
        {
            if (Task == null)
                Task = new FlowkaTask();

            Task.Title = TaskTitle;
            Task.Description = TaskDescription;
            Task.Priority = SelectedPriority?.Value ?? TaskPriority.Medium;
            Task.Status = SelectedStatus?.Value ?? FlowkaTaskStatus.Todo;
            Task.DueDate = TaskDueDate;

            if (IsNewTask)
            {
                await _taskRepository.AddAsync(Task);
                WeakReferenceMessenger.Default.Send(new TaskCreatedMessage(Task));
            }
            else
            {
                await _taskRepository.UpdateAsync(Task);
                WeakReferenceMessenger.Default.Send(new TaskUpdatedMessage(Task));
            }

            HasChanges = false;
            await DialogService.ShowToastAsync(Localize.Get("Task_Saved"));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Save task error: {ex.Message}");
            await DialogService.ShowAlertAsync(Localize.Get("Error"), Localize.Get("Task_SaveError"));
            return;
        }

        await NavigationService.GoBackAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Task == null || IsNewTask)
            return;

        var confirm = await DialogService.ShowConfirmationAsync(
            Localize.Get("Task_DeleteTitle"),
            Localize.Get("Task_DeleteConfirmMsg", Task.Title));

        if (!confirm)
            return;

        await _taskRepository.SoftDeleteAsync(Task.Id);
        WeakReferenceMessenger.Default.Send(new TaskDeletedMessage(Task.Id));
        await NavigationService.GoBackAsync();
    }

    [RelayCommand]
    private async Task ToggleCompletionAsync()
    {
        if (Task == null)
            return;

        if (Task.Status == FlowkaTaskStatus.Done)
        {
            Task.Reopen();
            SelectedStatus = StatusOptions.FirstOrDefault(s => s.Value == FlowkaTaskStatus.Todo);
        }
        else
        {
            Task.MarkAsCompleted();
            SelectedStatus = StatusOptions.FirstOrDefault(s => s.Value == FlowkaTaskStatus.Done);
        }

        await _taskRepository.UpdateAsync(Task);
        WeakReferenceMessenger.Default.Send(new TaskUpdatedMessage(Task));
    }

    [RelayCommand]
    private void SetDueDate(DateTime date)
    {
        TaskDueDate = date;
        HasChanges = true;
    }

    [RelayCommand]
    private void ClearDueDate()
    {
        TaskDueDate = null;
        HasChanges = true;
    }

    private async Task LoadLinkedNotesAsync()
    {
        if (Task == null) return;

        LinkedNotes.Clear();
        AvailableNotes.Clear();

        var notes = await _linkingService.GetNotesLinkedToTaskAsync(Task.Id);
        foreach (var note in notes.Where(n => !n.IsDeleted))
        {
            LinkedNotes.Add(note);
        }

        var allNotes = await _noteRepository.GetAllActiveAsync();
        foreach (var note in allNotes.Where(n => !LinkedNotes.Any(ln => ln.Id == n.Id)))
        {
            AvailableNotes.Add(note);
        }
    }

    [RelayCommand]
    private async Task LinkNoteAsync(Note note)
    {
        if (Task == null || note == null) return;

        await _linkingService.LinkNoteToTaskAsync(note.Id, Task.Id);
        LinkedNotes.Add(note);
        AvailableNotes.Remove(note);
        await DialogService.ShowToastAsync(Localize.Get("Task_LinkedTo", note.Title));
    }

    [RelayCommand]
    private async Task UnlinkNoteAsync(Note note)
    {
        if (Task == null || note == null) return;

        await _linkingService.UnlinkNoteFromTaskAsync(note.Id, Task.Id);
        LinkedNotes.Remove(note);
        AvailableNotes.Add(note);
        await DialogService.ShowToastAsync(Localize.Get("Task_UnlinkedFrom", note.Title));
    }

    [RelayCommand]
    private async Task OpenLinkedNoteAsync(Note note)
    {
        if (note == null) return;

        await NavigationService.NavigateToAsync("note/detail", new Dictionary<string, object>
        {
            { "noteId", note.Id }
        });
    }
}
