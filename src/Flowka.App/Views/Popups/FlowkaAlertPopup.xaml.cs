using CommunityToolkit.Maui.Views;

namespace Flowka.App.Views.Popups;

public partial class FlowkaAlertPopup : Popup
{
    private readonly bool _hasCancel;

    public FlowkaAlertPopup(string title, string message, string acceptButton = "OK", string? cancelButton = null)
    {
        InitializeComponent();

        TitleLabel.Text = title;
        MessageLabel.Text = message;
        AcceptButton.Text = acceptButton;

        _hasCancel = cancelButton != null;
        if (_hasCancel)
        {
            CancelButton.Text = cancelButton;
            CancelButton.IsVisible = true;
            ButtonsGrid.ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            };
        }
        else
        {
            ButtonsGrid.ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition(new GridLength(0)),
                new ColumnDefinition(GridLength.Star)
            };
        }
    }

    private void OnAcceptClicked(object? sender, EventArgs e)
    {
        Close(true);
    }

    private void OnCancelClicked(object? sender, EventArgs e)
    {
        Close(false);
    }
}
