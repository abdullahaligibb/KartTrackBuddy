using KartTrackBuddy.ViewModels;

namespace KartTrackBuddy.Views;

public partial class StatisticsPage : ContentPage
{
    private readonly StatisticsViewModel? _vm;

    public StatisticsPage()
    {
        InitializeComponent();

        _vm = Application.Current?.Handler?.MauiContext?.Services.GetService<StatisticsViewModel>();
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_vm != null)
            await _vm.LoadChartDataAsync();
    }
}
