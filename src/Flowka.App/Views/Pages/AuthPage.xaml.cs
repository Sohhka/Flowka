using Flowka.App.ViewModels;

namespace Flowka.App.Views.Pages;

public partial class AuthPage : ContentPage
{
    public AuthPage(AuthViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
