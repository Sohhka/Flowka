using CommunityToolkit.Maui.Views;

namespace Flowka.App.Views.Popups;

public partial class FlowkaActionSheetPopup : Popup
{
    public FlowkaActionSheetPopup(string title, string[] options, string cancelText = "Annuler")
    {
        InitializeComponent();

        TitleLabel.Text = title;
        CancelButton.Text = cancelText;

        foreach (var option in options)
        {
            var button = new Button
            {
                Text = option,
                HorizontalOptions = LayoutOptions.Fill,
                BackgroundColor = Application.Current!.RequestedTheme == AppTheme.Dark
                    ? Color.FromArgb("#30303F")
                    : Color.FromArgb("#E5DED9"),
                TextColor = Application.Current.RequestedTheme == AppTheme.Dark
                    ? Colors.White
                    : Color.FromArgb("#2D2D3A"),
                FontFamily = "InterMedium",
                FontSize = 14,
                CornerRadius = 10,
                Padding = new Thickness(16, 12),
                BorderWidth = 0
            };
            button.Clicked += (s, e) => Close(option);
            OptionsContainer.Children.Add(button);
        }
    }

    private void OnCancelClicked(object? sender, EventArgs e)
    {
        Close(null);
    }
}
