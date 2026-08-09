using KartTrackBuddy.Models;

namespace KartTrackBuddy.Views;

public partial class SuccessPage : ContentPage, IQueryAttributable
{
    public SuccessPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("entry", out var val) && val is LapTimeEntry entry)
            BindingContext = entry;
    }

    private async void OnAddAnotherClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("//addlap");
    private async void OnGoTimesClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("//times");
    private async void OnGoHomeClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("//home");
}
