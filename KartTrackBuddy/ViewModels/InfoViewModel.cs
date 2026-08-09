namespace KartTrackBuddy.ViewModels;

public class InfoViewModel : BaseViewModel
{
    public Command OpenRepoCommand { get; }
    public Command OpenMailCommand { get; }

    public InfoViewModel()
    {
        OpenRepoCommand = new Command(async () =>
        {
            await Launcher.Default.OpenAsync(new Uri("https://example.com"));
        });

        OpenMailCommand = new Command(async () =>
        {
            await Launcher.Default.OpenAsync(new Uri("mailto:you@example.com"));
        });
    }
}
