using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.ViewModels;

/// <summary>
/// ViewModel de base avec gestion du chargement et des erreurs
/// </summary>
public abstract partial class BaseViewModel : ObservableObject
{
    protected readonly INavigationService NavigationService;
    protected readonly IDialogService DialogService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    private bool _isBusy;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private bool _isRefreshing;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _hasError;

    public bool IsNotBusy => !IsBusy;

    protected BaseViewModel(INavigationService navigationService, IDialogService dialogService)
    {
        NavigationService = navigationService;
        DialogService = dialogService;
    }

    /// <summary>
    /// Initialisation du ViewModel (appelé après la construction)
    /// </summary>
    public virtual Task InitializeAsync() => Task.CompletedTask;

    /// <summary>
    /// Rafraîchissement des données
    /// </summary>
    [RelayCommand]
    protected virtual async Task RefreshAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsRefreshing = true;
            await LoadDataAsync();
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    /// <summary>
    /// Chargement des données (à surcharger)
    /// </summary>
    protected virtual Task LoadDataAsync() => Task.CompletedTask;

    /// <summary>
    /// Exécute une opération avec gestion du chargement et des erreurs
    /// </summary>
    protected async Task ExecuteAsync(Func<Task> operation, string? errorContext = null)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            ClearError();
            await operation();
        }
        catch (Exception ex)
        {
            SetError(ex, errorContext);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Exécute une opération avec retour de valeur
    /// </summary>
    protected async Task<T?> ExecuteAsync<T>(Func<Task<T>> operation, string? errorContext = null)
    {
        if (IsBusy)
            return default;

        try
        {
            IsBusy = true;
            ClearError();
            return await operation();
        }
        catch (Exception ex)
        {
            SetError(ex, errorContext);
            return default;
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Définit une erreur
    /// </summary>
    protected void SetError(Exception ex, string? context = null)
    {
        HasError = true;
        ErrorMessage = string.IsNullOrEmpty(context)
            ? ex.Message
            : $"{context}: {ex.Message}";
        System.Diagnostics.Debug.WriteLine($"[Error] {ErrorMessage}");
    }

    /// <summary>
    /// Efface l'erreur courante
    /// </summary>
    protected void ClearError()
    {
        HasError = false;
        ErrorMessage = null;
    }

    /// <summary>
    /// Navigation vers une route
    /// </summary>
    [RelayCommand]
    protected virtual async Task GoBackAsync()
    {
        if (NavigationService.CanGoBack)
            await NavigationService.GoBackAsync();
    }
}
