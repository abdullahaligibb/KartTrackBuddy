using KartTrackBuddy.Views;

namespace KartTrackBuddy;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(SuccessPage), typeof(SuccessPage));
        App.ApplyShellResources();
    }
}
