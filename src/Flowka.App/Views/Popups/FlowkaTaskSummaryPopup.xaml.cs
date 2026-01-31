using CommunityToolkit.Maui.Views;
using Flowka.App.Extensions;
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
            TaskPriority.Low => (Localize.Get("Task_Priority_Low"), Color.FromArgb("#5D9E7A")),
            TaskPriority.Medium => (Localize.Get("Task_Priority_Medium"), Color.FromArgb("#C9A25D")),
            TaskPriority.High => (Localize.Get("Task_Priority_High"), Color.FromArgb("#D18656")),
            TaskPriority.Critical => (Localize.Get("Task_Priority_Critical"), Color.FromArgb("#C75D5D")),
            _ => (Localize.Get("Task_Priority_None"), Color.FromArgb("#8585A0"))
        };
        PriorityLabel.Text = priorityText;
        PriorityLabel.TextColor = priorityColor;
        PriorityBar.Color = priorityColor;
        PriorityBar.IsVisible = task.Priority != TaskPriority.None;

        // Status
        StatusLabel.Text = task.Status switch
        {
            FlowkaTaskStatus.Todo => Localize.Get("Task_Status_Todo"),
            FlowkaTaskStatus.InProgress => Localize.Get("Task_Status_InProgress"),
            FlowkaTaskStatus.InReview => Localize.Get("Task_Status_InReview"),
            FlowkaTaskStatus.Done => Localize.Get("Task_Status_Done"),
            _ => Localize.Get("Task_Status_Todo")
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
