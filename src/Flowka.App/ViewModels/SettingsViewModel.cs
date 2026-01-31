using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Flowka.App.Extensions;
using Flowka.App.Services;
using Flowka.Core.Constants;
using Flowka.Core.Events;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.ViewModels;

/// <summary>
/// Represents a language option for the picker.
/// </summary>
public class LanguageOption
{
    public string Code { get; }
    public string DisplayName { get; }

    public LanguageOption(string code, string displayName)
    {
        Code = code;
        DisplayName = displayName;
    }

    public override string ToString() => DisplayName;
}

public partial class SettingsViewModel : BaseViewModel
{
    private readonly ISettingsService _settingsService;
    private readonly LocalizationService _localizationService;
    private readonly IExportService _exportService;

    [ObservableProperty]
    private FlowkaAppTheme _selectedTheme;

    [ObservableProperty]
    private bool _showCompletedTasks = true;

    [ObservableProperty]
    private bool _enableNotifications = true;

    [ObservableProperty]
    private bool _enableSounds = true;

    [ObservableProperty]
    private CalendarViewMode _defaultCalendarView;

    [ObservableProperty]
    private bool _compactMode;

    [ObservableProperty]
    private string _appVersion = AppConstants.AppVersion;

    [ObservableProperty]
    private LanguageOption _selectedLanguage = null!;

    public IEnumerable<FlowkaAppTheme> ThemeOptions => Enum.GetValues<FlowkaAppTheme>();
    public IEnumerable<CalendarViewMode> CalendarViewOptions => Enum.GetValues<CalendarViewMode>();

    public List<LanguageOption> LanguageOptions { get; } = new()
    {
        new LanguageOption("fr", "Français"),
        new LanguageOption("en", "English"),
        new LanguageOption("es", "Español"),
        new LanguageOption("de", "Deutsch"),
        new LanguageOption("it", "Italiano"),
    };

    public SettingsViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        ISettingsService settingsService,
        ILocalizationService localizationService,
        IExportService exportService)
        : base(navigationService, dialogService)
    {
        _settingsService = settingsService;
        _localizationService = (LocalizationService)localizationService;
        _exportService = exportService;
        Title = Localize.Get("Settings_Title");

        // Set current language
        var currentCode = _localizationService.CurrentCulture.TwoLetterISOLanguageName;
        _selectedLanguage = LanguageOptions.FirstOrDefault(l => l.Code == currentCode) ?? LanguageOptions[0];
    }

    public override Task InitializeAsync()
    {
        LoadSettings();
        return Task.CompletedTask;
    }

    private void LoadSettings()
    {
        SelectedTheme = _settingsService.Get("Theme", FlowkaAppTheme.Dark);
        ShowCompletedTasks = _settingsService.Get("ShowCompletedTasks", true);
        EnableNotifications = _settingsService.Get("EnableNotifications", true);
        EnableSounds = _settingsService.Get("EnableSounds", true);
        DefaultCalendarView = _settingsService.Get("DefaultCalendarView", CalendarViewMode.Week);
        CompactMode = _settingsService.Get("CompactMode", false);
    }

    partial void OnSelectedThemeChanged(FlowkaAppTheme value)
    {
        _ = SaveSettingAsync("Theme", value);
        ApplyTheme(value);
        WeakReferenceMessenger.Default.Send(new ThemeChangedMessage(value));
    }

    partial void OnSelectedLanguageChanged(LanguageOption value)
    {
        if (value == null) return;

        _localizationService.SetLanguage(value.Code);

        // Reload the app shell to apply the new language
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await DialogService.ShowAlertAsync(
                "Langue",
                value.Code == "fr"
                    ? "La langue a ete changee. L'application va se recharger."
                    : "Language has been changed. The application will reload.");

            if (Application.Current != null)
            {
                Application.Current.MainPage = new AppShell();
            }
        });
    }

    partial void OnShowCompletedTasksChanged(bool value)
    {
        _ = SaveSettingAsync("ShowCompletedTasks", value);
    }

    partial void OnEnableNotificationsChanged(bool value)
    {
        _ = SaveSettingAsync("EnableNotifications", value);
    }

    partial void OnEnableSoundsChanged(bool value)
    {
        _ = SaveSettingAsync("EnableSounds", value);
    }

    partial void OnDefaultCalendarViewChanged(CalendarViewMode value)
    {
        _ = SaveSettingAsync("DefaultCalendarView", value);
    }

    partial void OnCompactModeChanged(bool value)
    {
        _ = SaveSettingAsync("CompactMode", value);
    }

    private async Task SaveSettingAsync<T>(string key, T value)
    {
        await _settingsService.SetAsync(key, value);
    }

    private static void ApplyTheme(FlowkaAppTheme theme)
    {
        if (Application.Current == null)
            return;

        Application.Current.UserAppTheme = theme switch
        {
            FlowkaAppTheme.Light => Microsoft.Maui.ApplicationModel.AppTheme.Light,
            FlowkaAppTheme.Dark => Microsoft.Maui.ApplicationModel.AppTheme.Dark,
            FlowkaAppTheme.System => Microsoft.Maui.ApplicationModel.AppTheme.Unspecified,
            _ => Microsoft.Maui.ApplicationModel.AppTheme.Dark
        };
    }

    [RelayCommand]
    private async Task ExportDataAsync()
    {
        try
        {
            IsBusy = true;
            var data = await _exportService.ExportToJsonAsync();
            var exportPath = await _exportService.GetExportPathAsync();
            var fileName = $"flowka_export_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            var filePath = Path.Combine(exportPath, fileName);

            await File.WriteAllBytesAsync(filePath, data);

            await DialogService.ShowAlertAsync(
                Localize.Get("Settings_Export"),
                $"Données exportées vers:\n{filePath}");
        }
        catch (Exception ex)
        {
            await DialogService.ShowAlertAsync(
                Localize.Get("Error"),
                $"Erreur lors de l'export: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ImportDataAsync()
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = Localize.Get("Settings_Import"),
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".json" } },
                    { DevicePlatform.Android, new[] { "application/json" } },
                    { DevicePlatform.iOS, new[] { "public.json" } },
                    { DevicePlatform.MacCatalyst, new[] { "public.json" } }
                })
            });

            if (result == null)
                return;

            IsBusy = true;

            using var stream = await result.OpenReadAsync();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);
            var data = memoryStream.ToArray();

            var success = await _exportService.ImportFromJsonAsync(data);

            if (success)
            {
                await DialogService.ShowAlertAsync(
                    Localize.Get("Success"),
                    "Données importées avec succès!");
            }
            else
            {
                await DialogService.ShowAlertAsync(
                    Localize.Get("Error"),
                    "Erreur lors de l'import. Vérifiez le format du fichier.");
            }
        }
        catch (Exception ex)
        {
            await DialogService.ShowAlertAsync(
                Localize.Get("Error"),
                $"Erreur lors de l'import: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ClearAllDataAsync()
    {
        var confirm = await DialogService.ShowConfirmationAsync(
            Localize.Get("Settings_ClearData"),
            Localize.Get("Settings_ClearDataConfirm"),
            Localize.Get("Delete"),
            Localize.Get("Cancel"));

        if (!confirm)
            return;

        // TODO: Implémenter la suppression des données
        await DialogService.ShowToastAsync(Localize.Get("Success_Deleted"));
    }

    [RelayCommand]
    private async Task ShowAboutAsync()
    {
        await DialogService.ShowAlertAsync(
            Localize.Get("Settings_About"),
            $"Version {AppConstants.AppVersion}\n\n" +
            Localize.Get("AppTagline") + "\n\n" +
            "© 2026 Flowka");
    }
}
