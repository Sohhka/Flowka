using Flowka.App.ViewModels;

namespace Flowka.App.Views.Pages;

public partial class KanbanPage : ContentPage
{
    private readonly KanbanViewModel _viewModel;

    public KanbanPage(KanbanViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }
}
