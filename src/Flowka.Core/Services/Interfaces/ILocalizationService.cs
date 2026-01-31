using System.Globalization;

namespace Flowka.Core.Services.Interfaces;

/// <summary>
/// Service for managing application localization and translations.
/// </summary>
public interface ILocalizationService
{
    /// <summary>
    /// Gets the current culture.
    /// </summary>
    CultureInfo CurrentCulture { get; }

    /// <summary>
    /// Gets the list of supported cultures.
    /// </summary>
    IReadOnlyList<CultureInfo> SupportedCultures { get; }

    /// <summary>
    /// Gets a localized string by key.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <returns>The localized string or the key if not found.</returns>
    string GetString(string key);

    /// <summary>
    /// Gets a localized string by key with format arguments.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <param name="args">Format arguments.</param>
    /// <returns>The formatted localized string.</returns>
    string GetString(string key, params object[] args);

    /// <summary>
    /// Changes the application language.
    /// </summary>
    /// <param name="cultureCode">The culture code (e.g., "fr", "en", "es").</param>
    void SetLanguage(string cultureCode);

    /// <summary>
    /// Event raised when the language changes.
    /// </summary>
    event EventHandler<CultureInfo>? LanguageChanged;
}
