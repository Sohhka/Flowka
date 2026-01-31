using System.Security.Cryptography;
using System.Text.Json;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.Services;

/// <summary>
/// Service d'authentification local
/// </summary>
public class AuthService : IAuthService
{
    private const string SessionTokenKey = "flowka_session";
    private const string UsersListKey = "flowka_users";

    private User? _currentUser;

    public User? CurrentUser => _currentUser;
    public bool IsAuthenticated => _currentUser != null;

    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email))
            return AuthResult.Failed("L'email est requis");

        if (string.IsNullOrWhiteSpace(password))
            return AuthResult.Failed("Le mot de passe est requis");

        try
        {
            var users = await GetUsersAsync();
            var user = users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (user == null)
                return AuthResult.Failed("Aucun compte trouve avec cet email");

            if (!VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
                return AuthResult.Failed("Mot de passe incorrect");

            user.LastLoginDate = DateTime.UtcNow;
            await SaveUsersAsync(users);

            _currentUser = user;
            await SaveSessionAsync(user);

            return AuthResult.Succeeded(user);
        }
        catch (Exception ex)
        {
            return AuthResult.Failed($"Erreur lors de la connexion: {ex.Message}");
        }
    }

    public async Task<AuthResult> RegisterAsync(string email, string displayName, string password)
    {
        if (string.IsNullOrWhiteSpace(email))
            return AuthResult.Failed("L'email est requis");

        if (string.IsNullOrWhiteSpace(displayName))
            return AuthResult.Failed("Le nom d'affichage est requis");

        if (string.IsNullOrWhiteSpace(password))
            return AuthResult.Failed("Le mot de passe est requis");

        if (password.Length < 6)
            return AuthResult.Failed("Le mot de passe doit contenir au moins 6 caracteres");

        try
        {
            var users = await GetUsersAsync();

            if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                return AuthResult.Failed("Un compte existe deja avec cet email");

            var (hash, salt) = HashPassword(password);

            var user = new User
            {
                Id = Guid.NewGuid().ToString(),
                Email = email.ToLowerInvariant(),
                DisplayName = displayName,
                PasswordHash = hash,
                PasswordSalt = salt,
                LastLoginDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            users.Add(user);
            await SaveUsersAsync(users);

            _currentUser = user;
            await SaveSessionAsync(user);

            return AuthResult.Succeeded(user);
        }
        catch (Exception ex)
        {
            return AuthResult.Failed($"Erreur lors de l'inscription: {ex.Message}");
        }
    }

    public async Task LogoutAsync()
    {
        _currentUser = null;
        try
        {
            SecureStorage.Remove(SessionTokenKey);
            await Task.CompletedTask;
        }
        catch { }
    }

    public async Task<bool> TryAutoLoginAsync()
    {
        try
        {
            await SeedTestUserAsync();

            var sessionData = await SecureStorage.GetAsync(SessionTokenKey);
            if (string.IsNullOrEmpty(sessionData))
                return false;

            var sessionUser = JsonSerializer.Deserialize<User>(sessionData);
            if (sessionUser == null || string.IsNullOrEmpty(sessionUser.Id))
                return false;

            var users = await GetUsersAsync();
            var user = users.FirstOrDefault(u => u.Id == sessionUser.Id);

            if (user == null)
                return false;

            user.LastLoginDate = DateTime.UtcNow;
            await SaveUsersAsync(users);

            _currentUser = user;
            return true;
        }
        catch
        {
            return false;
        }
    }

    private async Task SeedTestUserAsync()
    {
        try
        {
            var users = await GetUsersAsync();

            if (users.Any(u => u.Email.Equals("test@flowka.app", StringComparison.OrdinalIgnoreCase)))
                return;

            var (hash, salt) = HashPassword("test123456");

            var testUser = new User
            {
                Id = "test-user-001",
                Email = "test@flowka.app",
                DisplayName = "Test User",
                PasswordHash = hash,
                PasswordSalt = salt,
                LastLoginDate = null,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            users.Add(testUser);
            await SaveUsersAsync(users);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error seeding test user: {ex.Message}");
        }
    }

    public async Task<AuthResult> UpdateProfileAsync(string displayName)
    {
        if (_currentUser == null)
            return AuthResult.Failed("Vous devez etre connecte");

        if (string.IsNullOrWhiteSpace(displayName))
            return AuthResult.Failed("Le nom d'affichage est requis");

        try
        {
            var users = await GetUsersAsync();
            var user = users.FirstOrDefault(u => u.Id == _currentUser.Id);

            if (user == null)
                return AuthResult.Failed("Utilisateur non trouve");

            user.DisplayName = displayName;
            user.UpdatedAt = DateTime.UtcNow;

            await SaveUsersAsync(users);

            _currentUser = user;
            await SaveSessionAsync(user);

            return AuthResult.Succeeded(user);
        }
        catch (Exception ex)
        {
            return AuthResult.Failed($"Erreur: {ex.Message}");
        }
    }

    public async Task<AuthResult> ChangePasswordAsync(string currentPassword, string newPassword)
    {
        if (_currentUser == null)
            return AuthResult.Failed("Vous devez etre connecte");

        if (string.IsNullOrWhiteSpace(currentPassword))
            return AuthResult.Failed("Le mot de passe actuel est requis");

        if (string.IsNullOrWhiteSpace(newPassword))
            return AuthResult.Failed("Le nouveau mot de passe est requis");

        if (newPassword.Length < 6)
            return AuthResult.Failed("Le nouveau mot de passe doit contenir au moins 6 caracteres");

        try
        {
            var users = await GetUsersAsync();
            var user = users.FirstOrDefault(u => u.Id == _currentUser.Id);

            if (user == null)
                return AuthResult.Failed("Utilisateur non trouve");

            if (!VerifyPassword(currentPassword, user.PasswordHash, user.PasswordSalt))
                return AuthResult.Failed("Mot de passe actuel incorrect");

            var (hash, salt) = HashPassword(newPassword);
            user.PasswordHash = hash;
            user.PasswordSalt = salt;
            user.UpdatedAt = DateTime.UtcNow;

            await SaveUsersAsync(users);

            _currentUser = user;
            await SaveSessionAsync(user);

            return AuthResult.Succeeded(user);
        }
        catch (Exception ex)
        {
            return AuthResult.Failed($"Erreur: {ex.Message}");
        }
    }

    #region Private Helpers

    private async Task<List<User>> GetUsersAsync()
    {
        try
        {
            var data = await SecureStorage.GetAsync(UsersListKey);
            if (string.IsNullOrEmpty(data))
                return new List<User>();

            return JsonSerializer.Deserialize<List<User>>(data) ?? new List<User>();
        }
        catch
        {
            return new List<User>();
        }
    }

    private async Task SaveUsersAsync(List<User> users)
    {
        var data = JsonSerializer.Serialize(users);
        await SecureStorage.SetAsync(UsersListKey, data);
    }

    private async Task SaveSessionAsync(User user)
    {
        var sessionData = JsonSerializer.Serialize(new { user.Id, user.Email });
        await SecureStorage.SetAsync(SessionTokenKey, sessionData);
    }

    private static (string hash, string salt) HashPassword(string password)
    {
        var saltBytes = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(saltBytes);
        }
        var salt = Convert.ToBase64String(saltBytes);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 100000, HashAlgorithmName.SHA256);
        var hashBytes = pbkdf2.GetBytes(32);
        var hash = Convert.ToBase64String(hashBytes);

        return (hash, salt);
    }

    private static bool VerifyPassword(string password, string hash, string salt)
    {
        try
        {
            var saltBytes = Convert.FromBase64String(salt);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 100000, HashAlgorithmName.SHA256);
            var hashBytes = pbkdf2.GetBytes(32);
            var computedHash = Convert.ToBase64String(hashBytes);
            return computedHash == hash;
        }
        catch
        {
            return false;
        }
    }

    #endregion
}
