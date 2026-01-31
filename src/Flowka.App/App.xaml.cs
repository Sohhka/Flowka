using Flowka.App.Views.Pages;
using Flowka.Core.Services.Interfaces;
using Flowka.Data.Context;

namespace Flowka.App;

public partial class App : Application
{
    private readonly FlowkaDatabase _database;
    private readonly IAuthService _authService;
    private readonly IServiceProvider _serviceProvider;

    public App(FlowkaDatabase database, IAuthService authService, IServiceProvider serviceProvider)
    {
        _database = database;
        _authService = authService;
        _serviceProvider = serviceProvider;

        InitializeComponent();

        // Thème par défaut : Dark
        UserAppTheme = AppTheme.Dark;

        // Page de chargement temporaire
        MainPage = new ContentPage
        {
            BackgroundColor = Color.FromArgb("#1A1625"),
            Content = new ActivityIndicator
            {
                IsRunning = true,
                Color = Color.FromArgb("#7C3AED"),
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            }
        };
    }

    protected override async void OnStart()
    {
        base.OnStart();

        // Initialiser la base de données
        await _database.InitializeAsync();

        // Tenter une reconnexion automatique
        var isAuthenticated = await _authService.TryAutoLoginAsync();

        if (isAuthenticated)
        {
            // Utilisateur connecté, afficher l'application principale
            MainPage = new AppShell();
        }
        else
        {
            // Pas connecté, afficher la page d'authentification
            MainPage = _serviceProvider.GetRequiredService<AuthPage>();
        }
    }

    protected override void OnSleep()
    {
        base.OnSleep();
    }

    protected override void OnResume()
    {
        base.OnResume();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = base.CreateWindow(activationState);

        // Configuration de la fenêtre pour desktop
#if WINDOWS || MACCATALYST
        window.Title = "Flowka";
        window.MinimumWidth = 1024;
        window.MinimumHeight = 768;
#endif

        return window;
    }
}
