using CommunityToolkit.Mvvm.ComponentModel;

namespace Flowka.Core.Models;

/// <summary>
/// Dossier pour organiser les notes
/// </summary>
public partial class NoteFolder : BaseEntity
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string? _parentFolderId;

    [ObservableProperty]
    private string _color = "#6C4BF4";

    [ObservableProperty]
    private string? _icon;

    [ObservableProperty]
    private int _order;

    [ObservableProperty]
    private List<string> _noteIds = new();

    [ObservableProperty]
    private List<string> _childFolderIds = new();

    [ObservableProperty]
    private bool _isExpanded = true;

    /// <summary>
    /// Nombre de notes dans le dossier
    /// </summary>
    public int NoteCount => NoteIds.Count;

    /// <summary>
    /// Vérifie si c'est un dossier racine
    /// </summary>
    public bool IsRoot => string.IsNullOrEmpty(ParentFolderId);
}
