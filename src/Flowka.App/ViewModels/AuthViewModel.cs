using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Flowka.App.Extensions;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.ViewModels;

public partial class AuthViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormTitle))]
    [NotifyPropertyChangedFor(nameof(Subtitle))]
    [NotifyPropertyChangedFor(nameof(SubmitButtonText))]
    [NotifyPropertyChangedFor(nameof(SwitchModeQuestion))]
    [NotifyPropertyChangedFor(nameof(SwitchModeLink))]
    [NotifyPropertyChangedFor(nameof(PasswordPlaceholder))]
    private bool _isRegisterMode;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _displayName = string.Empty;

    [ObservableProperty]
    private string _confirmPassword = string.Empty;

    [ObservableProperty]
    private bool _hasSuccess;

    [ObservableProperty]
    private string _successMessage = string.Empty;

    public string FormTitle => IsRegisterMode ? "Inscription" : "Connexion";
    public string Subtitle => IsRegisterMode ? "Creez votre compte" : "Votre productivite, simplifiee";
    public string SubmitButtonText => IsRegisterMode ? "Creer mon compte" : "Se connecter";
    public string SwitchModeQuestion => IsRegisterMode ? "Deja un compte ?" : "Pas encore de compte ?";
    public string SwitchModeLink => IsRegisterMode ? "Se connecter" : "Creer un compte";
    public string PasswordPlaceholder => IsRegisterMode ? "Minimum 6 caracteres" : "Votre mot de passe";

    public AuthViewModel(
        INavigationService navigationService,
        IDialogService dialogService,
        IAuthService authService)
        : base(navigationService, dialogService)
    {
        _authService = authService;
        Title = Localize.Get("Auth_Authentication");
    }

    [RelayCommand]
    private void ToggleMode()
    {
        IsRegisterMode = !IsRegisterMode;
        ClearMessages();
        if (!IsRegisterMode)
        {
            DisplayName = string.Empty;
            ConfirmPassword = string.Empty;
        }
    }

    [RelayCommand]
    private async Task SubmitAsync()
    {
        if (IsBusy) return;

        ClearMessages();

        if (IsRegisterMode)
            await RegisterAsync();
        else
            await LoginAsync();
    }

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email))
        {
            ShowError(Localize.Get("Error_EmailRequired"));
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ShowError(Localize.Get("Error_PasswordRequired"));
            return;
        }

        await ExecuteAsync(async () =>
        {
            var result = await _authService.LoginAsync(Email.Trim(), Password);

            if (result.Success)
            {
                if (Application.Current?.MainPage is not AppShell)
                {
                    Application.Current!.MainPage = new AppShell();
                }
                await Shell.Current.GoToAsync("//dashboard");
            }
            else
            {
                ShowError(result.ErrorMessage ?? Localize.Get("Error_ConnectionFailed"));
            }
        });
    }

    private async Task RegisterAsync()
    {
        if (string.IsNullOrWhiteSpace(DisplayName))
        {
            ShowError(Localize.Get("Error_DisplayNameRequired"));
            return;
        }

        if (string.IsNullOrWhiteSpace(Email))
        {
            ShowError(Localize.Get("Error_EmailRequired"));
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

        await ExecuteAsync(async () =>
        {
            var result = await _authService.RegisterAsync(
                Email.Trim(),
                DisplayName.Trim(),
                Password
            );

            if (result.Success)
            {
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

    private void ShowError(string message)
    {
        HasError = true;
        ErrorMessage = message;
        HasSuccess = false;
        SuccessMessage = string.Empty;
    }

    private void ClearMessages()
    {
        HasError = false;
        ErrorMessage = string.Empty;
        HasSuccess = false;
        SuccessMessage = string.Empty;
    }

    partial void OnEmailChanged(string value) => ClearMessages();
    partial void OnPasswordChanged(string value) => ClearMessages();
}
