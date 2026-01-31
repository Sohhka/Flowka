using CommunityToolkit.Mvvm.ComponentModel;

namespace Flowka.Core.Models;

/// <summary>
/// Entité de base avec identifiant unique et horodatage
/// </summary>
public abstract partial class BaseEntity : ObservableObject
{
    [ObservableProperty]
    private string _id = Guid.NewGuid().ToString();

    [ObservableProperty]
    private DateTime _createdAt = DateTime.UtcNow;

    [ObservableProperty]
    private DateTime _updatedAt = DateTime.UtcNow;

    [ObservableProperty]
    private bool _isDeleted;

    [ObservableProperty]
    private DateTime? _deletedAt;

    /// <summary>
    /// Marque l'entité comme modifiée
    /// </summary>
    public void MarkAsModified()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Suppression logique
    /// </summary>
    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        MarkAsModified();
    }

    /// <summary>
    /// Restauration après suppression logique
    /// </summary>
    public void Restore()
    {
        IsDeleted = false;
        DeletedAt = null;
        MarkAsModified();
    }
}
