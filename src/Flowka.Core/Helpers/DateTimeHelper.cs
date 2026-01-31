namespace Flowka.Core.Helpers;

/// <summary>
/// Helpers pour la gestion des dates
/// </summary>
public static class DateTimeHelper
{
    /// <summary>
    /// Retourne une description relative de la date (ex: "Aujourd'hui", "Demain", "Dans 3 jours")
    /// </summary>
    public static string GetRelativeDescription(DateTime? date)
    {
        if (!date.HasValue)
            return string.Empty;

        var today = DateTime.Today;
        var targetDate = date.Value.Date;
        var diff = (targetDate - today).Days;

        return diff switch
        {
            < -1 => $"Il y a {Math.Abs(diff)} jours",
            -1 => "Hier",
            0 => "Aujourd'hui",
            1 => "Demain",
            <= 7 => $"Dans {diff} jours",
            <= 30 => $"Dans {diff / 7} semaine(s)",
            _ => targetDate.ToString("dd MMM yyyy")
        };
    }

    /// <summary>
    /// Retourne une description de l'heure relative
    /// </summary>
    public static string GetRelativeTimeDescription(DateTime dateTime)
    {
        var now = DateTime.Now;
        var diff = now - dateTime;

        if (diff.TotalMinutes < 1)
            return "À l'instant";
        if (diff.TotalMinutes < 60)
            return $"Il y a {(int)diff.TotalMinutes} min";
        if (diff.TotalHours < 24)
            return $"Il y a {(int)diff.TotalHours}h";
        if (diff.TotalDays < 7)
            return $"Il y a {(int)diff.TotalDays} jour(s)";
        if (diff.TotalDays < 30)
            return $"Il y a {(int)(diff.TotalDays / 7)} semaine(s)";

        return dateTime.ToString("dd MMM yyyy");
    }

    /// <summary>
    /// Vérifie si la date est aujourd'hui
    /// </summary>
    public static bool IsToday(DateTime date) => date.Date == DateTime.Today;

    /// <summary>
    /// Vérifie si la date est demain
    /// </summary>
    public static bool IsTomorrow(DateTime date) => date.Date == DateTime.Today.AddDays(1);

    /// <summary>
    /// Vérifie si la date est cette semaine
    /// </summary>
    public static bool IsThisWeek(DateTime date)
    {
        var today = DateTime.Today;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
        var endOfWeek = startOfWeek.AddDays(6);
        return date.Date >= startOfWeek && date.Date <= endOfWeek;
    }

    /// <summary>
    /// Retourne le début de la semaine (lundi)
    /// </summary>
    public static DateTime GetStartOfWeek(DateTime date)
    {
        var diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.AddDays(-diff).Date;
    }

    /// <summary>
    /// Retourne le début du mois
    /// </summary>
    public static DateTime GetStartOfMonth(DateTime date) => new(date.Year, date.Month, 1);

    /// <summary>
    /// Retourne la fin du mois
    /// </summary>
    public static DateTime GetEndOfMonth(DateTime date) =>
        new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
}
