using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Flowka.App.Extensions;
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
        Title = Localize.Get("Auth_Login");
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
            ErrorMessage = Localize.Get("Error_InternetRequired");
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
                ErrorMessage = result.ErrorMessage ?? Localize.Get("Error_ConnectionFailed");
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
