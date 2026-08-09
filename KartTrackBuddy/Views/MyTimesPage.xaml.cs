using KartTrackBuddy.ViewModels;
using KartTrackBuddy.Models;

namespace KartTrackBuddy.Views;

public partial class MyTimesPage : ContentPage
{
    private readonly MyTimesViewModel? _vm;

    public MyTimesPage()
    {
        InitializeComponent();

        _vm = Application.Current?.Handler?.MauiContext?.Services.GetService<MyTimesViewModel>();
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_vm != null)
            await _vm.LoadAsync();
    }

    private async void OnGoHomeClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//home");
    }

    private async void OnEntrySelected(object sender, SelectionChangedEventArgs e)
    {
        if (sender is CollectionView collectionView)
            collectionView.SelectedItem = null;

        if (e.CurrentSelection.FirstOrDefault() is not LapTimeEntry entry || string.IsNullOrWhiteSpace(entry.Id))
            return;

        await OpenEntryForEditAsync(entry);
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: LapTimeEntry entry })
            return;

        await OpenEntryForEditAsync(entry);
    }

    private static Task OpenEntryForEditAsync(LapTimeEntry entry)
    {
        if (string.IsNullOrWhiteSpace(entry.Id))
            return Task.CompletedTask;

        return Shell.Current.GoToAsync($"//addlap?entryId={Uri.EscapeDataString(entry.Id)}");
    }
}
