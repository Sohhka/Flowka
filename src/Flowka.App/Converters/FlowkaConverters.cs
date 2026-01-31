using System.Globalization;
using Flowka.App.Extensions;
using Flowka.Core.Constants;

namespace Flowka.App.Converters;

/// <summary>
/// Convertit une priorité en couleur
/// </summary>
public class PriorityToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not TaskPriority priority)
            return Colors.Transparent;

        return priority switch
        {
            TaskPriority.Critical => Color.FromArgb(FlowkaColors.Alert),
            TaskPriority.High => Color.FromArgb("#FB923C"),
            TaskPriority.Medium => Color.FromArgb(FlowkaColors.Warning),
            TaskPriority.Low => Color.FromArgb(FlowkaColors.Success),
            _ => Colors.Transparent
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Convertit une priorité en visibilité (None = invisible)
/// </summary>
public class PriorityToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is TaskPriority priority)
            return priority != TaskPriority.None;
        return false;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Convertit un statut de tâche en booléen (Done = true)
/// </summary>
public class TaskStatusToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is FlowkaTaskStatus status)
            return status == FlowkaTaskStatus.Done;
        return false;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isCompleted)
            return isCompleted ? FlowkaTaskStatus.Done : FlowkaTaskStatus.Todo;
        return FlowkaTaskStatus.Todo;
    }
}

/// <summary>
/// Convertit un statut de tâche en texte de bouton
/// </summary>
public class TaskStatusToButtonTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is FlowkaTaskStatus status)
            return status == FlowkaTaskStatus.Done ? Localize.Get("Task_Reopen") : Localize.Get("Task_MarkComplete");
        return Localize.Get("Task_MarkComplete");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Vérifie si une valeur n'est pas null
/// </summary>
public class IsNotNullConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value != null;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Vérifie si une valeur est null
/// </summary>
public class IsNullConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value == null;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Vérifie si une chaîne n'est pas vide
/// </summary>
public class IsNotEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => !string.IsNullOrWhiteSpace(value?.ToString());

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Inverse un booléen
/// </summary>
public class InverseBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;
}

/// <summary>
/// Convertit un booléen en couleur
/// </summary>
public class BoolToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not bool boolValue || parameter is not string colorParams)
            return Colors.Transparent;

        var colors = colorParams.Split('|');
        if (colors.Length != 2)
            return Colors.Transparent;

        var colorKey = boolValue ? colors[0] : colors[1];
        return colorKey switch
        {
            "Primary700" => Color.FromArgb(FlowkaColors.Primary700),
            "Primary500" => Color.FromArgb(FlowkaColors.Primary500),
            "Primary300" => Color.FromArgb(FlowkaColors.Primary300),
            "Alert" => Color.FromArgb(FlowkaColors.Alert),
            "Success" => Color.FromArgb(FlowkaColors.Success),
            "DarkTextMuted" => Color.FromArgb("#9F93C8"),
            "White" => Colors.White,
            "Black" => Colors.Black,
            "Transparent" => Colors.Transparent,
            _ => Colors.Transparent
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Convertit un booléen en chaîne (true|false format)
/// </summary>
public class BoolToStringConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not bool boolValue || parameter is not string stringParams)
            return string.Empty;

        var strings = stringParams.Split('|');
        if (strings.Length != 2)
            return string.Empty;

        return boolValue ? strings[0] : strings[1];
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Convertit un booléen en image
/// </summary>
public class BoolToImageConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not bool boolValue || parameter is not string imageParams)
            return null;

        var images = imageParams.Split('|');
        if (images.Length != 2)
            return null;

        return boolValue ? images[0] : images[1];
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Convertit un booléen en opacité
/// </summary>
public class BoolToOpacityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && b ? 1.0 : 0.4;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Convertit un booléen en attributs de police
/// </summary>
public class BoolToFontAttributesConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && b ? FontAttributes.Bold : FontAttributes.None;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Convertit un int en booléen (>0 = true)
/// </summary>
public class IntToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is int i && i > 0;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Vérifie si un int est supérieur à 1
/// </summary>
public class IntGreaterThanOneConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is int i && i > 1;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Convertit une chaîne en couleur
/// </summary>
public class StringToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string colorString && !string.IsNullOrEmpty(colorString))
        {
            try
            {
                return Color.FromArgb(colorString);
            }
            catch
            {
                return Color.FromArgb(FlowkaColors.Primary500);
            }
        }
        return Color.FromArgb(FlowkaColors.Primary500);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Convertit un pourcentage (0-100) en décimal (0-1)
/// </summary>
public class PercentToDecimalConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double percent)
            return percent / 100.0;
        return 0.0;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double dec)
            return dec * 100.0;
        return 0.0;
    }
}

/// <summary>
/// Convertit un chemin de fichier en ImageSource
/// </summary>
public class FilePathToImageSourceConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string filePath && !string.IsNullOrEmpty(filePath))
        {
            try
            {
                if (File.Exists(filePath))
                {
                    return ImageSource.FromStream(() => File.OpenRead(filePath));
                }
            }
            catch { }
        }
        return null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Gère les DateTime nullable pour DatePicker
/// </summary>
public class NullableDateConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateTime date)
            return date;
        return DateTime.Today;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateTime date)
            return date as DateTime?;
        return null;
    }
}

/// <summary>
/// Convertit un enum en int pour les Picker
/// </summary>
public class EnumToIntConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Enum enumValue)
            return System.Convert.ToInt32(enumValue);
        return 0;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int intValue && parameter is Type enumType)
            return Enum.ToObject(enumType, intValue);
        return 0;
    }
}
