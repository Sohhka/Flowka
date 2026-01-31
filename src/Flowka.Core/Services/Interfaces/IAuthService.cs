using Flowka.Core.Models;

namespace Flowka.Core.Services.Interfaces;

/// <summary>
/// Service d'authentification
/// </summary>
public interface IAuthService
{
    User? CurrentUser { get; }
    bool IsAuthenticated { get; }
    Task<AuthResult> LoginAsync(string email, string password);
    Task<AuthResult> RegisterAsync(string email, string displayName, string password);
    Task LogoutAsync();
    Task<bool> TryAutoLoginAsync();
    Task<AuthResult> UpdateProfileAsync(string displayName);
    Task<AuthResult> ChangePasswordAsync(string currentPassword, string newPassword);
}

/// <summary>
/// Resultat d'une operation d'authentification
/// </summary>
public class AuthResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public User? User { get; set; }

    public static AuthResult Succeeded(User user) => new() { Success = true, User = user };
    public static AuthResult Failed(string message) => new() { Success = false, ErrorMessage = message };
}
