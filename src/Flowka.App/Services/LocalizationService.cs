using System.ComponentModel;
using System.Globalization;
using System.Resources;
using Flowka.App.Resources.Strings;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.Services;

/// <summary>
/// Service for managing application localization.
/// </summary>
public class LocalizationService : ILocalizationService, INotifyPropertyChanged
{
    private const string LanguagePreferenceKey = "app_language";
    private readonly ResourceManager _resourceManager;
    private CultureInfo _currentCulture;

    public event EventHandler<CultureInfo>? LanguageChanged;
    public event PropertyChangedEventHandler? PropertyChanged;

    public CultureInfo CurrentCulture => _currentCulture;

    public IReadOnlyList<CultureInfo> SupportedCultures { get; } = new List<CultureInfo>
    {
        new("fr"),     // French (default)
        new("en"),     // English
        new("es"),     // Spanish
        new("de"),     // German
        new("it"),     // Italian
        // Future languages can be added here:
        // new("pt"),  // Portuguese
        // new("zh"),  // Chinese
        // new("ja"),  // Japanese
    };

    public LocalizationService()
    {
        _resourceManager = new ResourceManager(typeof(AppStrings));

        // Load saved language preference or use system default
        var savedLanguage = Preferences.Get(LanguagePreferenceKey, null);

        if (!string.IsNullOrEmpty(savedLanguage) && IsLanguageSupported(savedLanguage))
        {
            _currentCulture = new CultureInfo(savedLanguage);
        }
        else
        {
            // Try to use system culture if supported, otherwise default to French
            var systemCulture = CultureInfo.CurrentCulture;
            var twoLetterCode = systemCulture.TwoLetterISOLanguageName;

            if (IsLanguageSupported(twoLetterCode))
            {
                _currentCulture = new CultureInfo(twoLetterCode);
            }
            else
            {
                _currentCulture = new CultureInfo("fr"); // Default to French
            }
        }

        ApplyCulture(_currentCulture);
    }

    public string GetString(string key)
    {
        try
        {
            var value = _resourceManager.GetString(key, _currentCulture);
            return value ?? key;
        }
        catch
        {
            return key;
        }
    }

    public string GetString(string key, params object[] args)
    {
        try
        {
            var format = GetString(key);
            return string.Format(format, args);
        }
        catch
        {
            return key;
        }
    }

    public void SetLanguage(string cultureCode)
    {
        if (!IsLanguageSupported(cultureCode))
        {
            throw new ArgumentException($"Language '{cultureCode}' is not supported.", nameof(cultureCode));
        }

        var newCulture = new CultureInfo(cultureCode);

        if (_currentCulture.TwoLetterISOLanguageName == newCulture.TwoLetterISOLanguageName)
        {
            return; // No change needed
        }

        _currentCulture = newCulture;
        ApplyCulture(_currentCulture);

        // Save preference
        Preferences.Set(LanguagePreferenceKey, cultureCode);

        // Notify listeners
        LanguageChanged?.Invoke(this, _currentCulture);
        OnPropertyChanged(nameof(CurrentCulture));
    }

    private bool IsLanguageSupported(string cultureCode)
    {
        return SupportedCultures.Any(c =>
            c.TwoLetterISOLanguageName.Equals(cultureCode, StringComparison.OrdinalIgnoreCase) ||
            c.Name.Equals(cultureCode, StringComparison.OrdinalIgnoreCase));
    }

    private static void ApplyCulture(CultureInfo culture)
    {
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Gets the display name for a language code.
    /// </summary>
    public string GetLanguageDisplayName(string cultureCode)
    {
        return cultureCode.ToLowerInvariant() switch
        {
            "fr" => GetString("Language_French"),
            "en" => GetString("Language_English"),
            "es" => GetString("Language_Spanish"),
            "de" => GetString("Language_German"),
            "it" => GetString("Language_Italian"),
            "pt" => GetString("Language_Portuguese"),
            "zh" => GetString("Language_Chinese"),
            "ja" => GetString("Language_Japanese"),
            _ => cultureCode
        };
    }
}
