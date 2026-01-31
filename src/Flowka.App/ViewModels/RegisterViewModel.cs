using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Flowka.App.Extensions;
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
        Title = Localize.Get("Auth_CreateAccountTitle");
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
            ShowError(Localize.Get("Error_EmailRequired"));
            return;
        }

        if (string.IsNullOrWhiteSpace(DisplayName))
        {
            ShowError(Localize.Get("Error_DisplayNameRequired"));
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ShowError(Localize.Get("Error_PasswordRequired"));
            return;
        }

        if (Password.Length < 6)
        {
            ShowError(Localize.Get("Error_PasswordMinLength"));
            return;
        }

        if (Password != ConfirmPassword)
        {
            ShowError(Localize.Get("Error_PasswordMismatch"));
            return;
        }

        // Vérifier la connexion internet
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            ShowError(Localize.Get("Error_InternetRequired"));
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
                ShowError(result.ErrorMessage ?? Localize.Get("Error_RegisterFailed"));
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
