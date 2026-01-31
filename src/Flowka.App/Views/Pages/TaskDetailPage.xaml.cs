using Flowka.App.ViewModels;
using Flowka.Core.Models;

namespace Flowka.App.Views.Pages;

public partial class TaskDetailPage : ContentPage
{
    private readonly TaskDetailViewModel _viewModel;

    public TaskDetailPage(TaskDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }

    private async void OnNotePickerSelectedIndexChanged(object? sender, EventArgs e)
    {
        if (sender is Picker picker && picker.SelectedItem is Note note)
        {
            await _viewModel.LinkNoteCommand.ExecuteAsync(note);
            picker.SelectedIndex = -1;
        }
    }
}
