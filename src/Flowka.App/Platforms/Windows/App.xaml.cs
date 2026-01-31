using Microsoft.UI.Xaml;

namespace Flowka.App.WinUI;

public partial class App : MauiWinUIApplication
{
    public App()
    {
        this.InitializeComponent();
    }

    protected override MauiApp CreateMauiApp() => Flowka.App.MauiProgram.CreateMauiApp();
}
