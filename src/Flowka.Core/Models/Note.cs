using CommunityToolkit.Mvvm.ComponentModel;

namespace Flowka.Core.Models;

/// <summary>
/// Modèle de note
/// </summary>
public partial class Note : BaseEntity
{
    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _content = string.Empty;

    [ObservableProperty]
    private string? _projectId;

    [ObservableProperty]
    private List<string> _tags = new();

    [ObservableProperty]
    private string? _color;

    [ObservableProperty]
    private bool _isPinned;

    [ObservableProperty]
    private bool _isFavorite;

    [ObservableProperty]
    private List<string> _linkedTaskIds = new();

    [ObservableProperty]
    private List<string> _linkedCalendarEventIds = new();

    [ObservableProperty]
    private string? _folderId;

    [ObservableProperty]
    private int _wordCount;

    [ObservableProperty]
    private int _characterCount;

    [ObservableProperty]
    private List<string> _imageIds = new();

    [ObservableProperty]
    private string? _firstImagePath;

    /// <summary>
    /// Verifie si la note contient des images
    /// </summary>
    public bool HasImages => ImageIds.Count > 0;

    /// <summary>
    /// Nombre d'images
    /// </summary>
    public int ImageCount => ImageIds.Count;

    /// <summary>
    /// Ajoute une image a la note
    /// </summary>
    public void AddImage(string imageId)
    {
        if (!ImageIds.Contains(imageId))
        {
            ImageIds.Add(imageId);
            MarkAsModified();
        }
    }

    /// <summary>
    /// Retire une image de la note
    /// </summary>
    public void RemoveImage(string imageId)
    {
        if (ImageIds.Remove(imageId))
        {
            MarkAsModified();
        }
    }

    /// <summary>
    /// Calcule les statistiques de contenu
    /// </summary>
    public void UpdateContentStats()
    {
        CharacterCount = Content?.Length ?? 0;
        WordCount = string.IsNullOrWhiteSpace(Content)
            ? 0
            : Content.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    /// <summary>
    /// Lien vers une tâche
    /// </summary>
    public void LinkTask(string taskId)
    {
        if (!LinkedTaskIds.Contains(taskId))
        {
            LinkedTaskIds.Add(taskId);
            MarkAsModified();
        }
    }

    /// <summary>
    /// Retire le lien vers une tâche
    /// </summary>
    public void UnlinkTask(string taskId)
    {
        if (LinkedTaskIds.Remove(taskId))
        {
            MarkAsModified();
        }
    }

    /// <summary>
    /// Lien vers un événement de calendrier
    /// </summary>
    public void LinkCalendarEvent(string eventId)
    {
        if (!LinkedCalendarEventIds.Contains(eventId))
        {
            LinkedCalendarEventIds.Add(eventId);
            MarkAsModified();
        }
    }

    /// <summary>
    /// Retire le lien vers un événement de calendrier
    /// </summary>
    public void UnlinkCalendarEvent(string eventId)
    {
        if (LinkedCalendarEventIds.Remove(eventId))
        {
            MarkAsModified();
        }
    }

    /// <summary>
    /// Vérifie si la note a des liens
    /// </summary>
    public bool HasLinks => LinkedTaskIds.Count > 0 || LinkedCalendarEventIds.Count > 0;

    /// <summary>
    /// Nombre total de liens
    /// </summary>
    public int TotalLinksCount => LinkedTaskIds.Count + LinkedCalendarEventIds.Count;

    /// <summary>
    /// Extrait un aperçu du contenu
    /// </summary>
    public string GetPreview(int maxLength = 150)
    {
        if (string.IsNullOrWhiteSpace(Content))
            return string.Empty;

        var preview = Content.Length <= maxLength
            ? Content
            : Content.Substring(0, maxLength) + "...";

        return preview.Replace("\n", " ").Replace("\r", "");
    }
}
