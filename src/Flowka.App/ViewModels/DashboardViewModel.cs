using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Flowka.App.Extensions;
using Flowka.Core.Constants;
using Flowka.Core.Events;
using Flowka.Core.Helpers;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.ViewModels;

/// <summary>
/// ViewModel du tableau de bord principal
/// </summary>
public partial class DashboardViewModel : BaseViewModel
{
    private readonly ITaskRepository _taskRepository;
    private readonly INoteRepository _noteRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly ICalendarRepository _calendarRepository;
    private readonly ISpotifyService _spotifyService;
    private readonly ISettingsService _settingsService;

    [ObservableProperty]
    private ObservableCollection<FlowkaTask> _todayTasks = new();

    [ObservableProperty]
    private ObservableCollection<FlowkaTask> _overdueTasks = new();

    [ObservableProperty]
    private ObservableCollection<FlowkaTask> _upcomingTasks = new();

    [ObservableProperty]
    private ObservableCollection<Note> _recentNotes = new();

    [ObservableProperty]
    private ObservableCollection<CalendarEvent> _todayEvents = new();

    [ObservableProperty]
    private ObservableCollection<CalendarEvent> _upcomingEvents = new();

    [ObservableProperty]
    private ObservableCollection<Project> _activeProjects = new();

    [ObservableProperty]
    private int _totalTasksCount;

    [ObservableProperty]
    private int _completedTasksCount;

    [ObservableProperty]
    private int _overdueTasksCount;

    [ObservableProperty]
    private double _completionRate;

    [ObservableProperty]
    private string _greeting = string.Empty;

    [ObservableProperty]
    private FlowkaTask? _selectedTask;

    [ObservableProperty]
    private bool _isSpotifyConnected;

    [ObservableProperty]
    private SpotifyTrackInfo? _currentTrack;

    public DashboardViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        ITaskRepository taskRepository,
        INoteRepository noteRepository,
        IProjectRepository projectRepository,
        ICalendarRepository calendarRepository,
        ISpotifyService spotifyService,
        ISettingsService settingsService)
        : base(navigationService, dialogService)
    {
        _taskRepository = taskRepository;
        _noteRepository = noteRepository;
        _projectRepository = projectRepository;
        _calendarRepository = calendarRepository;
        _spotifyService = spotifyService;
        _settingsService = settingsService;

        Title = Localize.Get("Dashboard_Title");
        UpdateGreeting();

        // S'abonner aux événements
        WeakReferenceMessenger.Default.Register<TaskUpdatedMessage>(this, async (r, m) => await RefreshAsync());
        WeakReferenceMessenger.Default.Register<TaskCreatedMessage>(this, async (r, m) => await RefreshAsync());
        WeakReferenceMessenger.Default.Register<TaskDeletedMessage>(this, async (r, m) => await RefreshAsync());
    }

    public override async Task InitializeAsync()
    {
        await LoadDataAsync();
    }

    protected override async Task LoadDataAsync()
    {
        await ExecuteAsync(async () =>
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var weekEnd = today.AddDays(7);

            // Charger les tâches
            var allTasks = (await _taskRepository.GetAllActiveAsync()).ToList();

            // Tâches du jour
            var todayTasksList = allTasks
                .Where(t => t.DueDate?.Date == today && t.Status != FlowkaTaskStatus.Done)
                .OrderBy(t => t.Priority)
                .ToList();
            TodayTasks = new ObservableCollection<FlowkaTask>(todayTasksList);

            // Tâches en retard
            var overdueList = allTasks
                .Where(t => t.IsOverdue)
                .OrderBy(t => t.DueDate)
                .ToList();
            OverdueTasks = new ObservableCollection<FlowkaTask>(overdueList);
            OverdueTasksCount = overdueList.Count;

            // Tâches à venir (7 jours)
            var upcomingList = allTasks
                .Where(t => t.DueDate?.Date > today && t.DueDate?.Date <= weekEnd && t.Status != FlowkaTaskStatus.Done)
                .OrderBy(t => t.DueDate)
                .Take(10)
                .ToList();
            UpcomingTasks = new ObservableCollection<FlowkaTask>(upcomingList);

            // Statistiques
            TotalTasksCount = allTasks.Count;
            CompletedTasksCount = allTasks.Count(t => t.Status == FlowkaTaskStatus.Done);
            CompletionRate = TotalTasksCount > 0 ? (double)CompletedTasksCount / TotalTasksCount * 100 : 0;

            // Notes récentes
            var recentNotesList = await _noteRepository.GetRecentAsync(5);
            RecentNotes = new ObservableCollection<Note>(recentNotesList);

            // Événements du jour
            var todayEventsList = await _calendarRepository.GetByDateAsync(today);
            TodayEvents = new ObservableCollection<CalendarEvent>(todayEventsList);

            // Événements à venir (7 jours)
            var upcomingEventsList = await _calendarRepository.GetByDateRangeAsync(today, weekEnd);
            UpcomingEvents = new ObservableCollection<CalendarEvent>(upcomingEventsList.OrderBy(e => e.StartDateTime).Take(5));

            // Projets actifs
            var projectsList = await _projectRepository.GetActiveAsync();
            ActiveProjects = new ObservableCollection<Project>(projectsList.Take(5));

            // Spotify
            IsSpotifyConnected = _spotifyService.IsConnected;
            if (IsSpotifyConnected)
            {
                CurrentTrack = await _spotifyService.GetCurrentTrackAsync();
            }
        });
    }

    private void UpdateGreeting()
    {
        var hour = DateTime.Now.Hour;
        Greeting = hour switch
        {
            < 12 => Localize.Get("Dashboard_Greeting_Morning"),
            < 18 => Localize.Get("Dashboard_Greeting_Afternoon"),
            _ => Localize.Get("Dashboard_Greeting_Evening")
        };
    }

    [RelayCommand]
    private async Task CreateTaskAsync()
    {
        await NavigationService.NavigateToAsync("task/new");
    }

    [RelayCommand]
    private async Task CreateNoteAsync()
    {
        await NavigationService.NavigateToAsync("note/new");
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
    private async Task OpenNoteAsync(Note note)
    {
        await NavigationService.NavigateToAsync("note/detail", new Dictionary<string, object>
        {
            { "noteId", note.Id }
        });
    }

    [RelayCommand]
    private async Task ToggleTaskCompletionAsync(FlowkaTask task)
    {
        if (task.Status == FlowkaTaskStatus.Done)
        {
            task.Reopen();
        }
        else
        {
            task.MarkAsCompleted();
        }

        await _taskRepository.UpdateAsync(task);
        WeakReferenceMessenger.Default.Send(new TaskUpdatedMessage(task));
    }

    [RelayCommand]
    private async Task GoToKanbanAsync()
    {
        await NavigationService.NavigateToAsync("kanban");
    }

    [RelayCommand]
    private async Task GoToCalendarAsync()
    {
        await NavigationService.NavigateToAsync("calendar");
    }

    [RelayCommand]
    private async Task OpenEventAsync(CalendarEvent calendarEvent)
    {
        await NavigationService.NavigateToAsync("event/detail", new Dictionary<string, object>
        {
            { "eventId", calendarEvent.Id }
        });
    }

    [RelayCommand]
    private async Task GoToNotesAsync()
    {
        await NavigationService.NavigateToAsync("notes");
    }

    [RelayCommand]
    private async Task GoToProjectAsync(Project project)
    {
        await NavigationService.NavigateToAsync("project/detail", new Dictionary<string, object>
        {
            { "projectId", project.Id }
        });
    }

    [RelayCommand]
    private async Task OpenSpotifyAsync()
    {
        try
        {
            await Browser.Default.OpenAsync(
                new Uri("https://open.spotify.com/"),
                BrowserLaunchMode.External);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Open Spotify error: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task SpotifyPlayPauseAsync()
    {
        if (CurrentTrack?.IsPlaying == true)
            await _spotifyService.PauseAsync();
        else
            await _spotifyService.PlayAsync();

        CurrentTrack = await _spotifyService.GetCurrentTrackAsync();
    }

    [RelayCommand]
    private async Task SpotifyNextAsync()
    {
        await _spotifyService.NextTrackAsync();
        CurrentTrack = await _spotifyService.GetCurrentTrackAsync();
    }

    [RelayCommand]
    private async Task SpotifyPreviousAsync()
    {
        await _spotifyService.PreviousTrackAsync();
        CurrentTrack = await _spotifyService.GetCurrentTrackAsync();
    }

    [RelayCommand]
    private async Task ConnectSpotifyAsync()
    {
        // Navigate to Profile flyout tab (not a pushed page)
        await Shell.Current.GoToAsync("//profile");
    }

    /// <summary>
    /// Retourne la description relative de la date d'échéance
    /// </summary>
    public static string GetDueDateDescription(DateTime? dueDate) =>
        DateTimeHelper.GetRelativeDescription(dueDate);
}
