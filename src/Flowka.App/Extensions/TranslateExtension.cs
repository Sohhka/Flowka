using Flowka.Core.Services.Interfaces;

namespace Flowka.App.Extensions;

/// <summary>
/// XAML markup extension for translating strings.
/// Usage: Text="{local:Translate Key=Dashboard_Title}"
/// </summary>
[ContentProperty(nameof(Key))]
public class TranslateExtension : IMarkupExtension<BindingBase>
{
    private static ILocalizationService? _localizationService;

    public string? Key { get; set; }

    public static void Initialize(ILocalizationService localizationService)
    {
        _localizationService = localizationService;
    }

    public BindingBase ProvideValue(IServiceProvider serviceProvider)
    {
        if (string.IsNullOrEmpty(Key))
        {
            return new Binding { Source = string.Empty };
        }

        return new Binding
        {
            Mode = BindingMode.OneWay,
            Path = nameof(TranslationSource.Value),
            Source = new TranslationSource(Key, _localizationService)
        };
    }

    object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider)
    {
        return ProvideValue(serviceProvider);
    }
}

/// <summary>
/// Source for translation bindings that updates when language changes.
/// </summary>
public class TranslationSource : BindableObject
{
    public static readonly BindableProperty ValueProperty =
        BindableProperty.Create(nameof(Value), typeof(string), typeof(TranslationSource), string.Empty);

    private readonly string _key;
    private readonly ILocalizationService? _localizationService;

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public TranslationSource(string key, ILocalizationService? localizationService)
    {
        _key = key;
        _localizationService = localizationService;

        UpdateValue();

        if (_localizationService != null)
        {
            _localizationService.LanguageChanged += OnLanguageChanged;
        }
    }

    private void OnLanguageChanged(object? sender, System.Globalization.CultureInfo e)
    {
        UpdateValue();
    }

    private void UpdateValue()
    {
        Value = _localizationService?.GetString(_key) ?? _key;
    }
}

/// <summary>
/// Static helper class for accessing translations in code.
/// </summary>
public static class Localize
{
    private static ILocalizationService? _service;

    public static void Initialize(ILocalizationService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets a translated string by key.
    /// </summary>
    public static string Get(string key)
    {
        return _service?.GetString(key) ?? key;
    }

    /// <summary>
    /// Gets a translated string by key with format arguments.
    /// </summary>
    public static string Get(string key, params object[] args)
    {
        return _service?.GetString(key, args) ?? key;
    }
}
