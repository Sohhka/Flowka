using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Flowka.App.Extensions;
using Flowka.Core.Constants;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.ViewModels;

/// <summary>
/// ViewModel pour la vue Calendrier
/// </summary>
public partial class CalendarViewModel : BaseViewModel
{
    private readonly ICalendarRepository _calendarRepository;
    private readonly ITaskRepository _taskRepository;
    private readonly IGoogleCalendarService _googleCalendarService;

    [ObservableProperty]
    private DateTime _selectedDate = DateTime.Today;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MonthYearDisplay))]
    private DateTime _displayMonth = DateTime.Today;

    [ObservableProperty]
    private CalendarViewMode _viewMode = CalendarViewMode.Month;

    [ObservableProperty]
    private ObservableCollection<CalendarEvent> _events = new();

    [ObservableProperty]
    private ObservableCollection<FlowkaTask> _tasksForSelectedDate = new();

    [ObservableProperty]
    private ObservableCollection<CalendarDayViewModel> _daysInMonth = new();

    [ObservableProperty]
    private CalendarEvent? _selectedEvent;

    [ObservableProperty]
    private bool _isGoogleCalendarConnected;

    [ObservableProperty]
    private bool _isSyncing;

    public CalendarViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        ICalendarRepository calendarRepository,
        ITaskRepository taskRepository,
        IGoogleCalendarService googleCalendarService)
        : base(navigationService, dialogService)
    {
        _calendarRepository = calendarRepository;
        _taskRepository = taskRepository;
        _googleCalendarService = googleCalendarService;
        Title = Localize.Get("Calendar_Title");
        IsGoogleCalendarConnected = _googleCalendarService.IsConnected;
    }

    public override async Task InitializeAsync()
    {
        await LoadDataAsync();
    }

    protected override async Task LoadDataAsync()
    {
        await ExecuteAsync(async () =>
        {
            await LoadMonthAsync();
            await LoadSelectedDateDataAsync();
        });
    }

    private async Task LoadMonthAsync()
    {
        var firstDayOfMonth = new DateTime(DisplayMonth.Year, DisplayMonth.Month, 1);
        var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

        // Charger les événements du mois
        var monthEvents = await _calendarRepository.GetByDateRangeAsync(firstDayOfMonth, lastDayOfMonth);
        var monthTasks = await _taskRepository.GetByDateRangeAsync(firstDayOfMonth, lastDayOfMonth);

        // Générer les jours du mois
        var days = new List<CalendarDayViewModel>();

        // Jours du mois précédent pour compléter la première semaine
        var startDayOfWeek = (int)firstDayOfMonth.DayOfWeek;
        var mondayOffset = startDayOfWeek == 0 ? 6 : startDayOfWeek - 1;
        for (int i = mondayOffset; i > 0; i--)
        {
            var date = firstDayOfMonth.AddDays(-i);
            days.Add(new CalendarDayViewModel(date, isCurrentMonth: false));
        }

        // Jours du mois courant
        for (var date = firstDayOfMonth; date <= lastDayOfMonth; date = date.AddDays(1))
        {
            var dayEvents = monthEvents.Where(e => e.OccursOn(date)).ToList();
            var dayTasks = monthTasks.Where(t => t.DueDate?.Date == date).ToList();
            days.Add(new CalendarDayViewModel(date, isCurrentMonth: true, dayEvents, dayTasks));
        }

        // Jours du mois suivant pour compléter la dernière semaine
        var daysToAdd = 7 - (days.Count % 7);
        if (daysToAdd < 7)
        {
            for (int i = 1; i <= daysToAdd; i++)
            {
                var date = lastDayOfMonth.AddDays(i);
                days.Add(new CalendarDayViewModel(date, isCurrentMonth: false));
            }
        }

        DaysInMonth = new ObservableCollection<CalendarDayViewModel>(days);
    }

    private async Task LoadSelectedDateDataAsync()
    {
        var events = await _calendarRepository.GetByDateAsync(SelectedDate);
        Events = new ObservableCollection<CalendarEvent>(events);

        var tasks = await _taskRepository.GetByDateRangeAsync(SelectedDate, SelectedDate.AddDays(1).AddTicks(-1));
        TasksForSelectedDate = new ObservableCollection<FlowkaTask>(tasks.Where(t => t.DueDate?.Date == SelectedDate));
    }

    partial void OnSelectedDateChanged(DateTime value)
    {
        _ = LoadSelectedDateDataAsync();
    }

    partial void OnDisplayMonthChanged(DateTime value)
    {
        _ = LoadMonthAsync();
    }

    [RelayCommand]
    private void SelectDate(DateTime date)
    {
        SelectedDate = date;
        if (date.Month != DisplayMonth.Month || date.Year != DisplayMonth.Year)
        {
            DisplayMonth = new DateTime(date.Year, date.Month, 1);
        }
    }

    [RelayCommand]
    private void GoToToday()
    {
        SelectedDate = DateTime.Today;
        DisplayMonth = DateTime.Today;
    }

    [RelayCommand]
    private void PreviousMonth()
    {
        DisplayMonth = DisplayMonth.AddMonths(-1);
    }

    [RelayCommand]
    private void NextMonth()
    {
        DisplayMonth = DisplayMonth.AddMonths(1);
    }

    [RelayCommand]
    private void ChangeViewMode(CalendarViewMode mode)
    {
        ViewMode = mode;
    }

    [RelayCommand]
    private async Task CreateEventAsync()
    {
        await NavigationService.NavigateToAsync("calendar/event", new Dictionary<string, object>
        {
            { "selectedDate", SelectedDate.ToString("yyyy-MM-dd") }
        });
    }

    [RelayCommand]
    private async Task OpenEventAsync(CalendarEvent evt)
    {
        SelectedEvent = evt;
        await NavigationService.NavigateToAsync("calendar/event", new Dictionary<string, object>
        {
            { "eventId", evt.Id }
        });
    }

    [RelayCommand]
    private async Task DeleteEventAsync(CalendarEvent evt)
    {
        var confirm = await DialogService.ShowConfirmationAsync(
            Localize.Get("Event_DeleteTitle"),
            Localize.Get("Event_DeleteConfirmMsg", evt.Title));

        if (!confirm)
            return;

        await _calendarRepository.SoftDeleteAsync(evt.Id);
        Events.Remove(evt);
        await LoadMonthAsync();
    }

    [RelayCommand]
    private async Task SyncGoogleCalendarAsync()
    {
        if (!_googleCalendarService.IsConnected)
        {
            await DialogService.ShowAlertAsync(
                Localize.Get("Calendar_GoogleCalendar"),
                Localize.Get("Calendar_GoogleCalendarMsg"));
            return;
        }

        IsSyncing = true;
        try
        {
            var result = await _googleCalendarService.SyncAsync();
            if (result.Success)
            {
                await DialogService.ShowToastAsync(
                    Localize.Get("Calendar_SyncComplete", result.ImportedCount, result.UpdatedCount));
                await LoadDataAsync();
            }
            else
            {
                await DialogService.ShowAlertAsync(Localize.Get("Error"), result.ErrorMessage ?? Localize.Get("Error_SyncFailed"));
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Google Calendar sync error: {ex.Message}");
            await DialogService.ShowAlertAsync(Localize.Get("Error"), Localize.Get("Error_SyncGoogleFailed"));
        }
        finally
        {
            IsSyncing = false;
        }
    }

    public string MonthYearDisplay
    {
        get
        {
            var month = DisplayMonth.ToString("MMMM yyyy");
            return char.ToUpper(month[0]) + month.Substring(1);
        }
    }
}

/// <summary>
/// ViewModel pour un jour du calendrier
/// </summary>
public partial class CalendarDayViewModel : ObservableObject
{
    [ObservableProperty]
    private DateTime _date;

    [ObservableProperty]
    private bool _isCurrentMonth;

    [ObservableProperty]
    private bool _isToday;

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private List<CalendarEvent> _events = new();

    [ObservableProperty]
    private List<FlowkaTask> _tasks = new();

    public int DayNumber => Date.Day;
    public bool HasEvents => Events.Count > 0 || Tasks.Count > 0;
    public int EventCount => Events.Count + Tasks.Count;

    public CalendarDayViewModel(DateTime date, bool isCurrentMonth, List<CalendarEvent>? events = null, List<FlowkaTask>? tasks = null)
    {
        Date = date;
        IsCurrentMonth = isCurrentMonth;
        IsToday = date.Date == DateTime.Today;
        Events = events ?? new List<CalendarEvent>();
        Tasks = tasks ?? new List<FlowkaTask>();
    }
}
