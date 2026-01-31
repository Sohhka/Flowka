using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.ViewModels;

public partial class RegisterViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _displayName = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _confirmPassword = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    public RegisterViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        IAuthService authService)
        : base(navigationService, dialogService)
    {
        _authService = authService;
        Title = "Créer un compte";
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        if (IsBusy) return;

        HasError = false;
        ErrorMessage = string.Empty;

        // Validation
        if (string.IsNullOrWhiteSpace(Email))
        {
            ShowError("L'email est requis");
            return;
        }

        if (string.IsNullOrWhiteSpace(DisplayName))
        {
            ShowError("Le nom d'affichage est requis");
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ShowError("Le mot de passe est requis");
            return;
        }

        if (Password.Length < 6)
        {
            ShowError("Le mot de passe doit contenir au moins 6 caractères");
            return;
        }

        if (Password != ConfirmPassword)
        {
            ShowError("Les mots de passe ne correspondent pas");
            return;
        }

        // Vérifier la connexion internet
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            ShowError("Une connexion internet est requise pour créer un compte.");
            return;
        }

        await ExecuteAsync(async () =>
        {
            var result = await _authService.RegisterAsync(
                Email.Trim(),
                DisplayName.Trim(),
                Password
            );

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
                ShowError(result.ErrorMessage ?? "Erreur lors de l'inscription");
            }
        });
    }

    [RelayCommand]
    private async Task GoToLoginAsync()
    {
        await NavigationService.GoBackAsync();
    }

    private void ShowError(string message)
    {
        HasError = true;
        ErrorMessage = message;
    }
}
