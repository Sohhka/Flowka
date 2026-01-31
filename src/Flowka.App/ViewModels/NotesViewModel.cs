using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Flowka.App.Extensions;
using Flowka.Core.Events;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.ViewModels;

/// <summary>
/// ViewModel pour la liste des notes
/// </summary>
public partial class NotesViewModel : BaseViewModel
{
    private readonly INoteRepository _noteRepository;
    private readonly IImageService _imageService;

    [ObservableProperty]
    private ObservableCollection<Note> _notes = new();

    [ObservableProperty]
    private ObservableCollection<Note> _filteredNotes = new();

    [ObservableProperty]
    private ObservableCollection<Note> _pinnedNotes = new();

    [ObservableProperty]
    private Note? _selectedNote;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private NotesSortMode _sortMode = NotesSortMode.ModifiedDate;

    [ObservableProperty]
    private bool _showPinnedSection = true;

    public NotesViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        INoteRepository noteRepository,
        IImageService imageService)
        : base(navigationService, dialogService)
    {
        _noteRepository = noteRepository;
        _imageService = imageService;
        Title = Localize.Get("Nav_Notes");

        WeakReferenceMessenger.Default.Register<NoteCreatedMessage>(this, async (r, m) => await RefreshAsync());
        WeakReferenceMessenger.Default.Register<NoteUpdatedMessage>(this, async (r, m) => await RefreshAsync());
        WeakReferenceMessenger.Default.Register<NoteDeletedMessage>(this, async (r, m) => await RefreshAsync());
    }

    public override async Task InitializeAsync()
    {
        await LoadDataAsync();
    }

    protected override async Task LoadDataAsync()
    {
        await ExecuteAsync(async () =>
        {
            var allNotes = await _noteRepository.GetAllActiveAsync();

            // Load first image path for notes with images
            foreach (var note in allNotes.Where(n => n.HasImages))
            {
                try
                {
                    var images = await _imageService.GetImagesForNoteAsync(note.Id);
                    var firstImage = images.FirstOrDefault();
                    if (firstImage != null)
                    {
                        note.FirstImagePath = firstImage.FilePath;
                    }
                }
                catch
                {
                    // Ignore image loading errors
                }
            }

            Notes = new ObservableCollection<Note>(allNotes);

            // Notes épinglées
            PinnedNotes = new ObservableCollection<Note>(allNotes.Where(n => n.IsPinned).OrderByDescending(n => n.UpdatedAt));

            ApplyFilter();
        });
    }

    partial void OnSearchQueryChanged(string value)
    {
        ApplyFilter();
    }

    partial void OnSortModeChanged(NotesSortMode value)
    {
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var filtered = Notes.Where(n => !n.IsPinned).AsEnumerable();

        // Recherche
        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var query = SearchQuery.ToLowerInvariant();
            filtered = filtered.Where(n =>
                n.Title.ToLowerInvariant().Contains(query) ||
                n.Content.ToLowerInvariant().Contains(query) ||
                n.Tags.Any(t => t.ToLowerInvariant().Contains(query)));
        }

        // Tri
        filtered = SortMode switch
        {
            NotesSortMode.Title => filtered.OrderBy(n => n.Title),
            NotesSortMode.CreatedDate => filtered.OrderByDescending(n => n.CreatedAt),
            NotesSortMode.ModifiedDate => filtered.OrderByDescending(n => n.UpdatedAt),
            _ => filtered.OrderByDescending(n => n.UpdatedAt)
        };

        FilteredNotes = new ObservableCollection<Note>(filtered);
    }

    [RelayCommand]
    private async Task CreateNoteAsync()
    {
        var note = new Note
        {
            Title = Localize.Get("Note_New"),
            Content = string.Empty
        };

        await _noteRepository.AddAsync(note);
        Notes.Insert(0, note);
        ApplyFilter();

        WeakReferenceMessenger.Default.Send(new NoteCreatedMessage(note));

        // Ouvrir directement en édition
        await OpenNoteAsync(note);
    }

    [RelayCommand]
    private async Task OpenNoteAsync(Note note)
    {
        SelectedNote = note;
        await NavigationService.NavigateToAsync("note/detail", new Dictionary<string, object>
        {
            { "noteId", note.Id }
        });
    }

    [RelayCommand]
    private async Task DeleteNoteAsync(Note note)
    {
        var confirm = await DialogService.ShowConfirmationAsync(
            Localize.Get("Note_DeleteTitle"),
            Localize.Get("Note_DeleteConfirmMsg", note.Title));

        if (!confirm)
            return;

        await _noteRepository.SoftDeleteAsync(note.Id);
        Notes.Remove(note);
        PinnedNotes.Remove(note);
        ApplyFilter();

        WeakReferenceMessenger.Default.Send(new NoteDeletedMessage(note.Id));
    }

    [RelayCommand]
    private async Task TogglePinAsync(Note note)
    {
        note.IsPinned = !note.IsPinned;
        await _noteRepository.UpdateAsync(note);

        if (note.IsPinned)
        {
            if (!PinnedNotes.Contains(note))
                PinnedNotes.Insert(0, note);
        }
        else
        {
            PinnedNotes.Remove(note);
        }

        ApplyFilter();
        WeakReferenceMessenger.Default.Send(new NoteUpdatedMessage(note));
    }

    [RelayCommand]
    private async Task ToggleFavoriteAsync(Note note)
    {
        note.IsFavorite = !note.IsFavorite;
        await _noteRepository.UpdateAsync(note);
        WeakReferenceMessenger.Default.Send(new NoteUpdatedMessage(note));
    }

    [RelayCommand]
    private void ChangeSortMode(NotesSortMode mode)
    {
        SortMode = mode;
    }

    [RelayCommand]
    private void ClearSearch()
    {
        SearchQuery = string.Empty;
    }
}

/// <summary>
/// Modes de tri des notes
/// </summary>
public enum NotesSortMode
{
    ModifiedDate,
    CreatedDate,
    Title
}
