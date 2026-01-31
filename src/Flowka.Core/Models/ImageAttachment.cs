using CommunityToolkit.Mvvm.ComponentModel;

namespace Flowka.Core.Models;

/// <summary>
/// Modele pour les images attachees aux notes et taches
/// </summary>
public partial class ImageAttachment : BaseEntity
{
    [ObservableProperty]
    private string _fileName = string.Empty;

    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string? _thumbnailPath;

    [ObservableProperty]
    private long _fileSize;

    [ObservableProperty]
    private int _width;

    [ObservableProperty]
    private int _height;

    [ObservableProperty]
    private string _mimeType = "image/jpeg";

    [ObservableProperty]
    private string? _caption;

    [ObservableProperty]
    private string? _parentNoteId;

    [ObservableProperty]
    private string? _parentTaskId;

    [ObservableProperty]
    private int _orderIndex;

    /// <summary>
    /// Taille du fichier formatee
    /// </summary>
    public string FormattedFileSize
    {
        get
        {
            if (FileSize < 1024)
                return $"{FileSize} B";
            if (FileSize < 1024 * 1024)
                return $"{FileSize / 1024.0:F1} KB";
            return $"{FileSize / (1024.0 * 1024.0):F1} MB";
        }
    }

    /// <summary>
    /// Dimensions formatees
    /// </summary>
    public string FormattedDimensions => $"{Width} x {Height}";

    /// <summary>
    /// Verifie si l'image a une miniature
    /// </summary>
    public bool HasThumbnail => !string.IsNullOrEmpty(ThumbnailPath);

    /// <summary>
    /// Extension du fichier
    /// </summary>
    public string FileExtension => Path.GetExtension(FileName)?.ToLowerInvariant() ?? string.Empty;

    /// <summary>
    /// Verifie si c'est une image valide basee sur l'extension
    /// </summary>
    public bool IsValidImage => FileExtension is ".jpg" or ".jpeg" or ".png" or ".gif" or ".webp" or ".bmp";
}
