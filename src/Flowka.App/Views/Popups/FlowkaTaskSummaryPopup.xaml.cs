using CommunityToolkit.Maui.Views;
using Flowka.Core.Constants;
using Flowka.Core.Models;

namespace Flowka.App.Views.Popups;

public partial class FlowkaTaskSummaryPopup : Popup
{
    public FlowkaTaskSummaryPopup(FlowkaTask task)
    {
        InitializeComponent();

        TitleLabel.Text = task.Title;

        // Priority
        var (priorityText, priorityColor) = task.Priority switch
        {
            TaskPriority.Low => ("Basse", Color.FromArgb("#5D9E7A")),
            TaskPriority.Medium => ("Moyenne", Color.FromArgb("#C9A25D")),
            TaskPriority.High => ("Haute", Color.FromArgb("#D18656")),
            TaskPriority.Critical => ("Critique", Color.FromArgb("#C75D5D")),
            _ => ("Aucune", Color.FromArgb("#8585A0"))
        };
        PriorityLabel.Text = priorityText;
        PriorityLabel.TextColor = priorityColor;
        PriorityBar.Color = priorityColor;
        PriorityBar.IsVisible = task.Priority != TaskPriority.None;

        // Status
        StatusLabel.Text = task.Status switch
        {
            FlowkaTaskStatus.Todo => "A faire",
            FlowkaTaskStatus.InProgress => "En cours",
            FlowkaTaskStatus.InReview => "En revision",
            FlowkaTaskStatus.Done => "Terminee",
            _ => "A faire"
        };

        // Description
        if (!string.IsNullOrEmpty(task.Description))
        {
            DescriptionLabel.Text = task.Description;
            DescriptionLabel.IsVisible = true;
        }
        else
        {
            DescriptionLabel.IsVisible = false;
        }

        // Due date
        if (task.DueDate.HasValue)
        {
            DueDateIcon.IsVisible = true;
            DueDateLabel.IsVisible = true;
            DueDateLabel.Text = task.DueDate.Value.ToString("dd MMMM yyyy");
            if (task.IsOverdue)
            {
                DueDateLabel.TextColor = Color.FromArgb("#C75D5D");
            }
        }

        // Tags
        if (task.Tags.Count > 0)
        {
            TagsIcon.IsVisible = true;
            TagsLabel.IsVisible = true;
            TagsLabel.Text = string.Join(", ", task.Tags);
        }

        // Image
        if (task.HasImages && !string.IsNullOrEmpty(task.FirstImagePath) && File.Exists(task.FirstImagePath))
        {
            ImageGrid.IsVisible = true;
            TaskImage.Source = ImageSource.FromStream(() => File.OpenRead(task.FirstImagePath));
            if (task.ImageCount > 1)
            {
                ImageCountBadge.IsVisible = true;
                ImageCountLabel.Text = $"+{task.ImageCount}";
            }
        }
    }

    private void OnCloseClicked(object? sender, EventArgs e)
    {
        Close();
    }
}
