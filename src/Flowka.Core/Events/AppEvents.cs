using CommunityToolkit.Mvvm.Messaging.Messages;
using Flowka.Core.Models;

namespace Flowka.Core.Events;

/// <summary>
/// Message envoyé lorsqu'une tâche est créée
/// </summary>
public class TaskCreatedMessage : ValueChangedMessage<FlowkaTask>
{
    public TaskCreatedMessage(FlowkaTask task) : base(task) { }
}

/// <summary>
/// Message envoyé lorsqu'une tâche est mise à jour
/// </summary>
public class TaskUpdatedMessage : ValueChangedMessage<FlowkaTask>
{
    public TaskUpdatedMessage(FlowkaTask task) : base(task) { }
}

/// <summary>
/// Message envoyé lorsqu'une tâche est supprimée
/// </summary>
public class TaskDeletedMessage : ValueChangedMessage<string>
{
    public TaskDeletedMessage(string taskId) : base(taskId) { }
}

/// <summary>
/// Message envoyé lorsqu'une tâche est déplacée dans le Kanban
/// </summary>
public class TaskMovedInKanbanMessage : ValueChangedMessage<(string TaskId, string FromColumnId, string ToColumnId, int NewOrder)>
{
    public TaskMovedInKanbanMessage(string taskId, string fromColumnId, string toColumnId, int newOrder)
        : base((taskId, fromColumnId, toColumnId, newOrder)) { }
}

/// <summary>
/// Message envoyé lorsqu'une note est créée
/// </summary>
public class NoteCreatedMessage : ValueChangedMessage<Note>
{
    public NoteCreatedMessage(Note note) : base(note) { }
}

/// <summary>
/// Message envoyé lorsqu'une note est mise à jour
/// </summary>
public class NoteUpdatedMessage : ValueChangedMessage<Note>
{
    public NoteUpdatedMessage(Note note) : base(note) { }
}

/// <summary>
/// Message envoyé lorsqu'une note est supprimée
/// </summary>
public class NoteDeletedMessage : ValueChangedMessage<string>
{
    public NoteDeletedMessage(string noteId) : base(noteId) { }
}

/// <summary>
/// Message envoyé lorsqu'un projet est sélectionné
/// </summary>
public class ProjectSelectedMessage : ValueChangedMessage<Project?>
{
    public ProjectSelectedMessage(Project? project) : base(project) { }
}

/// <summary>
/// Message envoyé lorsque le thème change
/// </summary>
public class ThemeChangedMessage : ValueChangedMessage<Constants.FlowkaAppTheme>
{
    public ThemeChangedMessage(Constants.FlowkaAppTheme theme) : base(theme) { }
}

/// <summary>
/// Message envoyé pour rafraîchir les données
/// </summary>
public class RefreshDataMessage : ValueChangedMessage<string>
{
    public RefreshDataMessage(string dataType = "all") : base(dataType) { }
}

/// <summary>
/// Message envoyé pour afficher un aperçu d'image en plein écran
/// </summary>
public class ImagePreviewRequestedMessage : ValueChangedMessage<string>
{
    public ImagePreviewRequestedMessage(string imagePath) : base(imagePath) { }
}
