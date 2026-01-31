using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Flowka.App.Extensions;
using Flowka.Core.Constants;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.ViewModels;

[QueryProperty(nameof(EventId), "eventId")]
[QueryProperty(nameof(SelectedDateParam), "selectedDate")]
public partial class EventDetailViewModel : BaseViewModel
{
    private readonly ICalendarRepository _calendarRepository;

    [ObservableProperty]
    private string? _eventId;

    [ObservableProperty]
    private string? _selectedDateParam;

    [ObservableProperty]
    private CalendarEvent? _event;

    [ObservableProperty]
    private string _eventTitle = string.Empty;

    [ObservableProperty]
    private string _eventDescription = string.Empty;

    [ObservableProperty]
    private DateTime _eventDate = DateTime.Today;

    [ObservableProperty]
    private TimeSpan _startTime = new TimeSpan(9, 0, 0);

    [ObservableProperty]
    private TimeSpan _endTime = new TimeSpan(10, 0, 0);

    [ObservableProperty]
    private bool _isAllDay;

    [ObservableProperty]
    private bool _isNewEvent;

    [ObservableProperty]
    private bool _hasChanges;

    public EventDetailViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        ICalendarRepository calendarRepository)
        : base(navigationService, dialogService)
    {
        _calendarRepository = calendarRepository;
        Title = Localize.Get("Event_Title");
    }

    public override async Task InitializeAsync()
    {
        if (string.IsNullOrEmpty(EventId))
        {
            IsNewEvent = true;
            Event = new CalendarEvent();
            Title = Localize.Get("Event_NewTitle");

            if (!string.IsNullOrEmpty(SelectedDateParam) && DateTime.TryParse(SelectedDateParam, out var date))
            {
                EventDate = date;
            }
        }
        else
        {
            await LoadEventAsync();
        }
    }

    partial void OnEventIdChanged(string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            _ = LoadEventAsync();
        }
    }

    private async Task LoadEventAsync()
    {
        if (string.IsNullOrEmpty(EventId))
            return;

        await ExecuteAsync(async () =>
        {
            Event = await _calendarRepository.GetByIdAsync(EventId);
            if (Event != null)
            {
                EventTitle = Event.Title;
                EventDescription = Event.Description;
                EventDate = Event.StartDateTime.Date;
                StartTime = Event.StartDateTime.TimeOfDay;
                EndTime = Event.EndDateTime.TimeOfDay;
                IsAllDay = Event.IsAllDay;
                Title = Event.Title;
            }
            HasChanges = false;
        });
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(EventTitle))
            {
                await DialogService.ShowAlertAsync(Localize.Get("Error"), Localize.Get("Error_RequiredField"));
                return;
            }

            if (EndTime <= StartTime && !IsAllDay)
            {
                await DialogService.ShowAlertAsync(Localize.Get("Error"), Localize.Get("Event_EndTimeError"));
                return;
            }

            await ExecuteAsync(async () =>
            {
                if (Event == null)
                    Event = new CalendarEvent();

                Event.Title = EventTitle;
                Event.Description = EventDescription ?? string.Empty;
                Event.StartDateTime = EventDate.Date.Add(StartTime);
                Event.EndDateTime = EventDate.Date.Add(EndTime);
                Event.IsAllDay = IsAllDay;

                if (string.IsNullOrEmpty(Event.Color))
                    Event.Color = FlowkaColors.Primary500;

                if (IsNewEvent)
                {
                    await _calendarRepository.AddAsync(Event);
                }
                else
                {
                    await _calendarRepository.UpdateAsync(Event);
                }

                HasChanges = false;
                await DialogService.ShowToastAsync(Localize.Get("Event_Saved"));
                await NavigationService.GoBackAsync();
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[SaveAsync Error] {ex}");
            try { await DialogService.ShowAlertAsync(Localize.Get("Error"), Localize.Get("Event_SaveError")); } catch { }
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Event == null || IsNewEvent)
            return;

        var confirm = await DialogService.ShowConfirmationAsync(
            Localize.Get("Event_DeleteTitle"),
            Localize.Get("Event_DeleteConfirmMsg", Event.Title));

        if (!confirm)
            return;

        await _calendarRepository.SoftDeleteAsync(Event.Id);
        await NavigationService.GoBackAsync();
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        if (HasChanges)
        {
            var confirm = await DialogService.ShowConfirmationAsync(
                Localize.Get("Event_CancelChanges"),
                Localize.Get("Event_CancelChangesConfirm"));

            if (!confirm)
                return;
        }

        await NavigationService.GoBackAsync();
    }
}
