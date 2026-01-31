using Flowka.App.ViewModels;
using Flowka.Core.Models;

namespace Flowka.App.Views.Pages;

public partial class NoteDetailPage : ContentPage
{
    private readonly NoteDetailViewModel _viewModel;

    public NoteDetailPage(NoteDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    private async void OnTaskPickerSelectedIndexChanged(object? sender, EventArgs e)
    {
        if (sender is Picker picker && picker.SelectedItem is FlowkaTask task)
        {
            await _viewModel.LinkTaskCommand.ExecuteAsync(task);
            picker.SelectedIndex = -1;
        }
    }
}
