using KartTrackBuddy.ViewModels;

namespace KartTrackBuddy.Views;

public partial class AddLapTimePage : ContentPage, IQueryAttributable
{
    private readonly AddLapTimeViewModel? _vm;
    private string? _entryId;

    public AddLapTimePage()
    {
        InitializeComponent();

        _vm = Application.Current?.Handler?.MauiContext?.Services.GetService<AddLapTimeViewModel>();
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_vm == null) return;

        if (!_vm.Tracks.Any() || !string.IsNullOrWhiteSpace(_entryId))
        {
            await _vm.InitAsync(_entryId);
            _entryId = null;
        }
        else
            _vm.ApplyUserDefaults();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _entryId = query.TryGetValue("entryId", out var value) ? value?.ToString() : null;
    }

    private void Indoor_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (!e.Value) return;
        if (BindingContext is AddLapTimeViewModel vm)
            vm.Environment = "Indoor";
    }

    private void Outdoor_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (!e.Value) return;
        if (BindingContext is AddLapTimeViewModel vm)
            vm.Environment = "Outdoor";
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        if (BindingContext is AddLapTimeViewModel vm)
            await vm.CancelAsync();
    }
}
