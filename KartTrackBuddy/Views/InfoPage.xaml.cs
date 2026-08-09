namespace KartTrackBuddy.Views;

public partial class InfoPage : ContentPage
{
    public string AppMetaText { get; }

    public InfoPage()
    {
        InitializeComponent();

        var version = AppInfo.VersionString;
        var build = AppInfo.BuildString;

        AppMetaText = $"Version {version} (Build {build})";
        BindingContext = this;
    }

    private async void OnOpenKartingTipsClicked(object sender, EventArgs e)
    {
        await Launcher.Default.OpenAsync("https://en.wikipedia.org/wiki/Kart_racing");
    }

}
