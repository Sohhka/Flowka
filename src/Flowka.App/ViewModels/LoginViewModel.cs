using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    public LoginViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        IAuthService authService)
        : base(navigationService, dialogService)
    {
        _authService = authService;
        Title = "Connexion";
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy) return;

        HasError = false;
        ErrorMessage = string.Empty;

        // Vérifier la connexion internet
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            HasError = true;
            ErrorMessage = "Une connexion internet est requise pour se connecter.";
            return;
        }

        await ExecuteAsync(async () =>
        {
            var result = await _authService.LoginAsync(Email.Trim(), Password);

            if (result.Success)
            {
                // Naviguer vers le tableau de bord
                if (Application.Current?.MainPage is not AppShell)
                {
                    Application.Current!.MainPage = new AppShell();
                }
                await Shell.Current.GoToAsync("//dashboard");
            }
            else
            {
                HasError = true;
                ErrorMessage = result.ErrorMessage ?? "Erreur de connexion";
            }
        });
    }

    [RelayCommand]
    private async Task GoToRegisterAsync()
    {
        await NavigationService.NavigateToAsync("register");
    }

    partial void OnEmailChanged(string value)
    {
        HasError = false;
    }

    partial void OnPasswordChanged(string value)
    {
        HasError = false;
    }
}
