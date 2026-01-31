namespace Flowka.Core.Constants;

/// <summary>
/// Constantes globales de l'application
/// </summary>
public static class AppConstants
{
    public const string AppName = "Flowka";
    public const string AppVersion = "1.0.0";
    public const string DatabaseName = "flowka.db3";

    // Animation Timings (ms)
    public const int AnimationFast = 150;
    public const int AnimationNormal = 200;
    public const int AnimationSlow = 250;

    // Typography
    public const string FontFamilyTitle = "Montserrat";
    public const string FontFamilyBody = "Inter";

    // Icon Stroke
    public const double IconStrokeWidth = 2.0;

    // Default Values
    public const int DefaultKanbanColumnCount = 4;
    public const int MaxRecentNotes = 10;
    public const int MaxRecentTasks = 20;
}

/// <summary>
/// Priorités des tâches
/// </summary>
public enum TaskPriority
{
    None = 0,
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

/// <summary>
/// Statuts des tâches
/// </summary>
public enum FlowkaTaskStatus
{
    Todo = 0,
    InProgress = 1,
    InReview = 2,
    Done = 3,
    Archived = 4
}

/// <summary>
/// Types de répétition pour les tâches récurrentes
/// </summary>
public enum RecurrenceType
{
    None = 0,
    Daily = 1,
    Weekly = 2,
    Monthly = 3,
    Yearly = 4,
    Custom = 5
}

/// <summary>
/// Modes de vue du calendrier
/// </summary>
public enum CalendarViewMode
{
    Day = 0,
    Week = 1,
    Month = 2
}

/// <summary>
/// Thèmes de l'application
/// </summary>
public enum FlowkaAppTheme
{
    Dark = 0,
    Light = 1,
    System = 2
}
