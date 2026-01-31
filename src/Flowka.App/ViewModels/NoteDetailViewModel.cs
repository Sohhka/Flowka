using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Flowka.App.Extensions;
using Flowka.Core.Events;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.ViewModels;

[QueryProperty(nameof(NoteId), "noteId")]
public partial class NoteDetailViewModel : BaseViewModel
{
    private readonly INoteRepository _noteRepository;
    private readonly IImageService _imageService;
    private readonly ILinkingService _linkingService;
    private readonly ITaskRepository _taskRepository;

    [ObservableProperty]
    private string? _noteId;

    [ObservableProperty]
    private Note? _note;

    [ObservableProperty]
    private string _noteTitle = string.Empty;

    [ObservableProperty]
    private string _noteContent = string.Empty;

    [ObservableProperty]
    private bool _isEditing;

    [ObservableProperty]
    private bool _hasChanges;

    [ObservableProperty]
    private ObservableCollection<ImageAttachment> _images = new();

    [ObservableProperty]
    private ObservableCollection<FlowkaTask> _linkedTasks = new();

    [ObservableProperty]
    private ObservableCollection<CalendarEvent> _linkedEvents = new();

    [ObservableProperty]
    private ObservableCollection<FlowkaTask> _availableTasks = new();

    public NoteDetailViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        INoteRepository noteRepository,
        IImageService imageService,
        ILinkingService linkingService,
        ITaskRepository taskRepository)
        : base(navigationService, dialogService)
    {
        _noteRepository = noteRepository;
        _imageService = imageService;
        _linkingService = linkingService;
        _taskRepository = taskRepository;
        Title = Localize.Get("Note_Edit");
    }

    partial void OnNoteIdChanged(string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            _ = LoadNoteAsync();
        }
    }

    partial void OnNoteTitleChanged(string value)
    {
        HasChanges = true;
    }

    partial void OnNoteContentChanged(string value)
    {
        HasChanges = true;
    }

    private async Task LoadNoteAsync()
    {
        if (string.IsNullOrEmpty(NoteId))
            return;

        await ExecuteAsync(async () =>
        {
            Note = await _noteRepository.GetByIdAsync(NoteId);
            if (Note != null)
            {
                NoteTitle = Note.Title;
                NoteContent = Note.Content;
                Title = Note.Title;
                await LoadImagesAsync();
                await LoadLinkedItemsAsync();
            }
            HasChanges = false;
        });
    }

    private async Task LoadImagesAsync()
    {
        if (Note == null) return;

        Images.Clear();
        var images = await _imageService.GetImagesForNoteAsync(Note.Id);
        foreach (var image in images)
        {
            Images.Add(image);
        }
    }

    private async Task LoadLinkedItemsAsync()
    {
        if (Note == null) return;

        LinkedTasks.Clear();
        LinkedEvents.Clear();

        var tasks = await _linkingService.GetTasksLinkedToNoteAsync(Note.Id);
        foreach (var task in tasks.Where(t => !t.IsDeleted))
        {
            LinkedTasks.Add(task);
        }

        var events = await _linkingService.GetCalendarEventsLinkedToNoteAsync(Note.Id);
        foreach (var evt in events.Where(e => !e.IsDeleted))
        {
            LinkedEvents.Add(evt);
        }

        // Load available tasks for linking
        await LoadAvailableTasksAsync();
    }

    private async Task LoadAvailableTasksAsync()
    {
        AvailableTasks.Clear();
        var allTasks = await _taskRepository.GetAllActiveAsync();
        foreach (var task in allTasks.Where(t => !LinkedTasks.Any(lt => lt.Id == t.Id)))
        {
            AvailableTasks.Add(task);
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (Note == null)
            return;

        try
        {
            Note.Title = NoteTitle;
            Note.Content = NoteContent;
            await _noteRepository.UpdateAsync(Note);
            HasChanges = false;

            WeakReferenceMessenger.Default.Send(new NoteUpdatedMessage(Note));
            await DialogService.ShowToastAsync(Localize.Get("Note_Saved"));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Save note error: {ex.Message}");
            await DialogService.ShowAlertAsync(Localize.Get("Error"), Localize.Get("Note_SaveError"));
            return;
        }

        await NavigationService.GoBackAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Note == null)
            return;

        var confirm = await DialogService.ShowConfirmationAsync(
            Localize.Get("Note_DeleteTitle"),
            Localize.Get("Note_DeleteConfirmMsg", Note.Title));

        if (!confirm)
            return;

        await _noteRepository.SoftDeleteAsync(Note.Id);
        WeakReferenceMessenger.Default.Send(new NoteDeletedMessage(Note.Id));
        await NavigationService.GoBackAsync();
    }

    [RelayCommand]
    private async Task TogglePinAsync()
    {
        if (Note == null)
            return;

        Note.IsPinned = !Note.IsPinned;
        await _noteRepository.UpdateAsync(Note);
        WeakReferenceMessenger.Default.Send(new NoteUpdatedMessage(Note));
    }

    [RelayCommand]
    private async Task ToggleFavoriteAsync()
    {
        if (Note == null)
            return;

        Note.IsFavorite = !Note.IsFavorite;
        await _noteRepository.UpdateAsync(Note);
        WeakReferenceMessenger.Default.Send(new NoteUpdatedMessage(Note));
    }

    [RelayCommand]
    private void StartEditing()
    {
        IsEditing = true;
    }

    [RelayCommand]
    private async Task StopEditingAsync()
    {
        if (HasChanges)
        {
            await SaveAsync();
        }
        IsEditing = false;
    }

    [RelayCommand]
    private async Task AddImageAsync()
    {
        if (Note == null) return;

        var image = await _imageService.PickAndSaveImageAsync();
        if (image != null)
        {
            await _imageService.AttachImageToNoteAsync(image.Id, Note.Id);
            Note.ImageIds.Add(image.Id);
            await _noteRepository.UpdateAsync(Note);
            Images.Add(image);
            HasChanges = true;
        }
    }

    [ObservableProperty]
    private bool _isImagePreviewVisible;

    [ObservableProperty]
    private string? _previewImagePath;

    [RelayCommand]
    private void PreviewImage(ImageAttachment image)
    {
        if (image == null || string.IsNullOrEmpty(image.FilePath))
            return;

        PreviewImagePath = image.FilePath;
        IsImagePreviewVisible = true;
    }

    [RelayCommand]
    private void CloseImagePreview()
    {
        IsImagePreviewVisible = false;
        PreviewImagePath = null;
    }

    [RelayCommand]
    private async Task RemoveImageAsync(ImageAttachment image)
    {
        if (Note == null || image == null) return;

        var confirm = await DialogService.ShowConfirmationAsync(
            Localize.Get("Note_DeleteImageTitle"),
            Localize.Get("Note_DeleteImageConfirm"));

        if (!confirm) return;

        await _imageService.DeleteImageAsync(image.Id);
        Note.ImageIds.Remove(image.Id);
        await _noteRepository.UpdateAsync(Note);
        Images.Remove(image);
    }

    [RelayCommand]
    private async Task LinkTaskAsync(FlowkaTask task)
    {
        if (Note == null || task == null) return;

        await _linkingService.LinkNoteToTaskAsync(Note.Id, task.Id);
        LinkedTasks.Add(task);
        AvailableTasks.Remove(task);
        await DialogService.ShowToastAsync(Localize.Get("Note_LinkedTo", task.Title));
    }

    [RelayCommand]
    private async Task UnlinkTaskAsync(FlowkaTask task)
    {
        if (Note == null || task == null) return;

        await _linkingService.UnlinkNoteFromTaskAsync(Note.Id, task.Id);
        LinkedTasks.Remove(task);
        AvailableTasks.Add(task);
        await DialogService.ShowToastAsync(Localize.Get("Note_UnlinkedFrom", task.Title));
    }

    [RelayCommand]
    private async Task OpenLinkedTaskAsync(FlowkaTask task)
    {
        if (task == null) return;

        await NavigationService.NavigateToAsync("task/detail", new Dictionary<string, object>
        {
            { "taskId", task.Id }
        });
    }
}
