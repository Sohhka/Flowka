using CommunityToolkit.Mvvm.ComponentModel;

namespace Flowka.Core.Models;

/// <summary>
/// Represente un utilisateur de l'application
/// </summary>
public partial class User : BaseEntity
{
    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _displayName = string.Empty;

    [ObservableProperty]
    private DateTime? _lastLoginDate;

    /// <summary>
    /// Hash du mot de passe (ne jamais stocker en clair)
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Sel pour le hash du mot de passe
    /// </summary>
    public string PasswordSalt { get; set; } = string.Empty;
}
