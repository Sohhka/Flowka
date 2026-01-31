using Flowka.App.ViewModels;

namespace Flowka.App.Views.Pages;

public partial class EventDetailPage : ContentPage
{
    public EventDetailPage(EventDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is EventDetailViewModel vm)
        {
            await vm.InitializeAsync();
        }
    }
}
