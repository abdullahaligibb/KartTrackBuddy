using KartTrackBuddy.ViewModels;

namespace KartTrackBuddy.Views;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel? _viewModel;

    public HomePage()
    {
        InitializeComponent();

        _viewModel = Application.Current?.Handler?.MauiContext?.Services.GetService<HomeViewModel>();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_viewModel != null)
            await _viewModel.LoadBestTimesAsync();
    }

    private async void OnAddLapClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//addlap");
    }

    private async void OnTimesClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//times");
    }

    private async void OnInfoClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//info");
    }

    private async void OnFaqClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//faq");
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//settings");
    }
}
