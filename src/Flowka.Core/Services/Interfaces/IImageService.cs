using Flowka.Core.Models;

namespace Flowka.Core.Services.Interfaces;

/// <summary>
/// Service pour gerer les images attachees
/// </summary>
public interface IImageService
{
    /// <summary>
    /// Selectionne une image depuis l'appareil
    /// </summary>
    Task<ImageAttachment?> PickAndSaveImageAsync();

    /// <summary>
    /// Selectionne plusieurs images depuis l'appareil
    /// </summary>
    Task<IEnumerable<ImageAttachment>> PickAndSaveMultipleImagesAsync();

    /// <summary>
    /// Recupere une image par son ID
    /// </summary>
    Task<ImageAttachment?> GetImageAsync(string imageId);

    /// <summary>
    /// Recupere toutes les images d'une note
    /// </summary>
    Task<IEnumerable<ImageAttachment>> GetImagesForNoteAsync(string noteId);

    /// <summary>
    /// Recupere toutes les images d'une tache
    /// </summary>
    Task<IEnumerable<ImageAttachment>> GetImagesForTaskAsync(string taskId);

    /// <summary>
    /// Supprime une image
    /// </summary>
    Task DeleteImageAsync(string imageId);

    /// <summary>
    /// Attache une image a une note
    /// </summary>
    Task AttachImageToNoteAsync(string imageId, string noteId);

    /// <summary>
    /// Attache une image a une tache
    /// </summary>
    Task AttachImageToTaskAsync(string imageId, string taskId);

    /// <summary>
    /// Detache une image d'une note
    /// </summary>
    Task DetachImageFromNoteAsync(string imageId, string noteId);

    /// <summary>
    /// Detache une image d'une tache
    /// </summary>
    Task DetachImageFromTaskAsync(string imageId, string taskId);
}
