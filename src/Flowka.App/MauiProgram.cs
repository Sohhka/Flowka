using CommunityToolkit.Maui;
using Flowka.App.Extensions;
using Flowka.App.Services;
using Flowka.App.ViewModels;
using Flowka.App.Views.Pages;
using Flowka.Core.Services.Interfaces;
using Flowka.Data.Context;
using Flowka.Data.Repositories;
using Microsoft.Extensions.Logging;
// Font Awesome icons are loaded via manual font registration below

namespace Flowka.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                // Montserrat pour les titres
                fonts.AddFont("Montserrat-Bold.ttf", "MontserratBold");
                fonts.AddFont("Montserrat-SemiBold.ttf", "MontserratSemiBold");
                fonts.AddFont("Montserrat-Regular.ttf", "Montserrat");

                // Inter pour le corps de texte
                fonts.AddFont("Inter-Regular.ttf", "Inter");
                fonts.AddFont("Inter-Medium.ttf", "InterMedium");
                fonts.AddFont("Inter-SemiBold.ttf", "InterSemiBold");
                fonts.AddFont("Inter-Bold.ttf", "InterBold");

                // Font Awesome icons
                fonts.AddFont("fa-solid-900.ttf", "FASolid");
                fonts.AddFont("fa-regular-400.ttf", "FARegular");
                fonts.AddFont("fa-brands-400.ttf", "FABrands");
            });

        // Configuration du logging
#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Enregistrement des services
        RegisterServices(builder.Services);

        // Enregistrement des ViewModels
        RegisterViewModels(builder.Services);

        // Enregistrement des Pages
        RegisterPages(builder.Services);

        var app = builder.Build();

        // Initialize localization
        InitializeLocalization(app.Services);

        return app;
    }

    private static void InitializeLocalization(IServiceProvider services)
    {
        var localizationService = services.GetRequiredService<ILocalizationService>();
        TranslateExtension.Initialize(localizationService);
        Localize.Initialize(localizationService);
    }

    private static void RegisterServices(IServiceCollection services)
    {
        // Database
        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "flowka.db3");
        services.AddSingleton(new FlowkaDatabase(databasePath));

        // Repositories
        services.AddSingleton<ITaskRepository, TaskRepository>();
        services.AddSingleton<INoteRepository, NoteRepository>();
        services.AddSingleton<IProjectRepository, ProjectRepository>();
        services.AddSingleton<IKanbanRepository, KanbanRepository>();
        services.AddSingleton<ICalendarRepository, CalendarRepository>();

        // Services
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<IAuthService, AuthService>();
        services.AddSingleton<ILocalizationService, LocalizationService>();
        services.AddSingleton<ILinkingService, LinkingService>();
        services.AddSingleton<IExportService, ExportService>();
        services.AddSingleton<IImageService, ImageService>();
        services.AddSingleton<IReminderService, ReminderService>();
        services.AddSingleton<ISpotifyService, SpotifyService>();
        services.AddSingleton<IGoogleCalendarService, GoogleCalendarService>();
    }

    private static void RegisterViewModels(IServiceCollection services)
    {
        services.AddTransient<AuthViewModel>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<RegisterViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<KanbanViewModel>();
        services.AddTransient<CalendarViewModel>();
        services.AddTransient<NotesViewModel>();
        services.AddTransient<NoteDetailViewModel>();
        services.AddTransient<TaskDetailViewModel>();
        services.AddTransient<EventDetailViewModel>();
        services.AddTransient<ProfileViewModel>();
        services.AddTransient<SettingsViewModel>();
    }

    private static void RegisterPages(IServiceCollection services)
    {
        services.AddTransient<AuthPage>();
        services.AddTransient<LoginPage>();
        services.AddTransient<RegisterPage>();
        services.AddTransient<DashboardPage>();
        services.AddTransient<KanbanPage>();
        services.AddTransient<CalendarPage>();
        services.AddTransient<NotesPage>();
        services.AddTransient<NoteDetailPage>();
        services.AddTransient<TaskDetailPage>();
        services.AddTransient<EventDetailPage>();
        services.AddTransient<ProfilePage>();
        services.AddTransient<SettingsPage>();
    }
}
