using CommunityToolkit.Maui.Views;

namespace Flowka.App.Views.Popups;

public partial class FlowkaPromptPopup : Popup
{
    public FlowkaPromptPopup(string title, string message, string placeholder = "", string? initialValue = null)
    {
        InitializeComponent();

        TitleLabel.Text = title;
        MessageLabel.Text = message;
        InputEntry.Placeholder = placeholder;

        if (!string.IsNullOrEmpty(initialValue))
        {
            InputEntry.Text = initialValue;
        }

        // Focus the entry after the popup is shown
        Opened += (s, e) => InputEntry.Focus();
    }

    private void OnAcceptClicked(object? sender, EventArgs e)
    {
        Close(InputEntry.Text);
    }

    private void OnCancelClicked(object? sender, EventArgs e)
    {
        Close(null);
    }

    private void OnEntryCompleted(object? sender, EventArgs e)
    {
        Close(InputEntry.Text);
    }
}
