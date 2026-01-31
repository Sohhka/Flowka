using CommunityToolkit.Mvvm.ComponentModel;
using Flowka.Core.Constants;

namespace Flowka.Core.Models;

/// <summary>
/// Paramètres utilisateur
/// </summary>
public partial class UserSettings : ObservableObject
{
    [ObservableProperty]
    private FlowkaAppTheme _theme = FlowkaAppTheme.Dark;

    [ObservableProperty]
    private string _language = "fr";

    [ObservableProperty]
    private bool _showCompletedTasks = true;

    [ObservableProperty]
    private bool _enableNotifications = true;

    [ObservableProperty]
    private bool _enableSounds = true;

    [ObservableProperty]
    private bool _autoStartWithSystem;

    [ObservableProperty]
    private bool _minimizeToTray = true;

    [ObservableProperty]
    private CalendarViewMode _defaultCalendarView = CalendarViewMode.Week;

    [ObservableProperty]
    private int _defaultReminderMinutes = 30;

    [ObservableProperty]
    private string? _defaultKanbanBoardId;

    [ObservableProperty]
    private bool _enableCloudSync;

    [ObservableProperty]
    private string? _cloudSyncAccountId;

    [ObservableProperty]
    private DateTime? _lastSyncDate;

    [ObservableProperty]
    private bool _isFirstLaunch = true;

    [ObservableProperty]
    private string _accentColor = FlowkaColors.Primary500;

    [ObservableProperty]
    private bool _compactMode;

    [ObservableProperty]
    private bool _showTaskDueDates = true;

    [ObservableProperty]
    private bool _showTaskPriorities = true;

    [ObservableProperty]
    private int _sidebarWidth = 280;

    [ObservableProperty]
    private bool _isSidebarCollapsed;
}
