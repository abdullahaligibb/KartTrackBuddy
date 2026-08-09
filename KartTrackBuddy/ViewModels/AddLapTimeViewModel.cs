using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using KartTrackBuddy.Models;
using KartTrackBuddy.Services;
using KartTrackBuddy.Views;
using Microsoft.Maui.Storage;

namespace KartTrackBuddy.ViewModels;

public class AddLapTimeViewModel : BaseViewModel
{
    private readonly IDataStore _store;
    private string? _editingEntryId;

    public ObservableCollection<Track> Tracks { get; } = new();

    public bool IsEditMode => !string.IsNullOrWhiteSpace(_editingEntryId);
    public string PageTitle => IsEditMode ? "Rundenzeit bearbeiten" : "Neue Rundenzeit";

    private Track? _selectedTrack;
    public Track? SelectedTrack
    {
        get => _selectedTrack;
        set { _selectedTrack = value; OnPropertyChanged(); ValidateAll(); }
    }

    private DateTime _selectedDate = DateTime.Today;
    public DateTime SelectedDate
    {
        get => _selectedDate;
        set { _selectedDate = value; OnPropertyChanged(); }
    }

    private string _lapTimeText = "";
    public string LapTimeText
    {
        get => _lapTimeText;
        set { _lapTimeText = value; OnPropertyChanged(); ValidateAll(); }
    }

    private string _environment = "Indoor";
    public string Environment
    {
        get => _environment;
        set { _environment = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsIndoor)); OnPropertyChanged(nameof(IsOutdoor)); }
    }

    public bool IsIndoor => Environment == "Indoor";
    public bool IsOutdoor => Environment == "Outdoor";

    private string _kartNumberText = "";
    public string KartNumberText
    {
        get => _kartNumberText;
        set { _kartNumberText = value; OnPropertyChanged(); ValidateAll(); }
    }

    private bool _showTimeError;
    public bool ShowTimeError
    {
        get => _showTimeError;
        set { _showTimeError = value; OnPropertyChanged(); }
    }

    private bool _showKartError;
    public bool ShowKartError
    {
        get => _showKartError;
        set { _showKartError = value; OnPropertyChanged(); }
    }

    private bool _canSave;
    public bool CanSave
    {
        get => _canSave;
        set { _canSave = value; OnPropertyChanged(); }
    }

    public Command SetIndoorCommand { get; }
    public Command SetOutdoorCommand { get; }
    public Command SaveCommand { get; }
    public Command CancelCommand { get; }
    public Command AddTrackCommand { get; }

    public AddLapTimeViewModel(IDataStore store)
    {
        _store = store;

        SetIndoorCommand = new Command(() => Environment = "Indoor");
        SetOutdoorCommand = new Command(() => Environment = "Outdoor");

        SaveCommand = new Command(async () => await SaveAsync(), () => CanSave);
        CancelCommand = new Command(async () => await CancelAsync());
        AddTrackCommand = new Command(async () => await AddTrackAsync());
    }

    public async Task InitAsync(string? entryId = null)
    {
        await LoadTracksAsync();

        if (!string.IsNullOrWhiteSpace(entryId))
        {
            await LoadEntryForEditAsync(entryId);
        }
        else
        {
            _editingEntryId = null;
            OnPropertyChanged(nameof(IsEditMode));
            OnPropertyChanged(nameof(PageTitle));
            ApplyUserDefaults();
        }

        if (SelectedTrack == null && Tracks.Any())
            SelectedTrack = Tracks.First();

        ValidateAll();
    }

    public void ApplyUserDefaults()
    {
        bool indoorDefault = Preferences.Get("IndoorDefault", false);
        Environment = indoorDefault ? "Indoor" : "Outdoor";

        string defaultTrack = Preferences.Get("DefaultTrack", string.Empty);

        if (!string.IsNullOrEmpty(defaultTrack) && Tracks.Any())
        {
            var preferred = Tracks.FirstOrDefault(t => t.Name == defaultTrack);
            if (preferred != null)
                SelectedTrack = preferred;
        }
    }

    private async Task AddTrackAsync()
    {
        var page = Shell.Current.CurrentPage;
        if (page == null) return;

        var name = await page.DisplayPromptAsync(
            "Neue Strecke",
            "Name der neuen Strecke eingeben:",
            "Hinzufügen",
            "Abbrechen",
            "Streckenname",
            maxLength: 50,
            keyboard: Keyboard.Text);

        if (string.IsNullOrWhiteSpace(name)) return;

        name = name.Trim();

        if (name.Length < 2)
        {
            await page.DisplayAlert("Fehler", "Der Streckenname muss mindestens 2 Zeichen lang sein.", "OK");
            return;
        }

        var track = new Track { Name = name };

        try
        {
            await _store.AddTrackAsync(track);
        }
        catch (InvalidOperationException ex)
        {
            await page.DisplayAlert("Fehler", ex.Message, "OK");
            return;
        }

        await LoadTracksAsync();
        SelectedTrack = Tracks.FirstOrDefault(t => t.Id == track.Id);
    }

    private async Task LoadTracksAsync()
    {
        Tracks.Clear();
        var tracks = await _store.GetTracksAsync();
        foreach (var t in tracks) Tracks.Add(t);
    }

    private async Task LoadEntryForEditAsync(string entryId)
    {
        var entry = await _store.GetLapTimeByIdAsync(entryId);
        if (entry == null)
        {
            _editingEntryId = null;
            OnPropertyChanged(nameof(IsEditMode));
            OnPropertyChanged(nameof(PageTitle));
            ApplyUserDefaults();
            return;
        }

        _editingEntryId = entry.Id;
        SelectedTrack = Tracks.FirstOrDefault(t => t.Id == entry.TrackId)
            ?? Tracks.FirstOrDefault(t => t.Name == entry.TrackName);
        SelectedDate = entry.Date;
        LapTimeText = entry.TimeText;
        Environment = entry.Environment;
        KartNumberText = entry.KartNumber?.ToString() ?? "";

        OnPropertyChanged(nameof(IsEditMode));
        OnPropertyChanged(nameof(PageTitle));
    }

    private void ValidateAll()
    {
        var timeOk = TryParseLapTimeMs(LapTimeText, out _);
        ShowTimeError = !string.IsNullOrWhiteSpace(LapTimeText) && !timeOk;

        var kartOk = string.IsNullOrWhiteSpace(KartNumberText) || (int.TryParse(KartNumberText, out var k) && k >= 1 && k <= 99);
        ShowKartError = !string.IsNullOrWhiteSpace(KartNumberText) && !kartOk;

        var trackOk = SelectedTrack != null;

        CanSave = trackOk && timeOk && kartOk;
        SaveCommand.ChangeCanExecute();
    }

    private static bool TryParseLapTimeMs(string input, out int ms)
    {
        ms = 0;
        if (string.IsNullOrWhiteSpace(input)) return false;

        var match = Regex.Match(input.Trim(), @"^(?<m>\d{1,2}):(?<s>\d{2})\.(?<ms>\d{2,3})$");
        if (!match.Success) return false;

        var m = int.Parse(match.Groups["m"].Value);
        var s = int.Parse(match.Groups["s"].Value);
        var frac = match.Groups["ms"].Value;

        if (s < 0 || s > 59) return false;

        var milli = frac.Length == 2 ? int.Parse(frac) * 10 : int.Parse(frac);

        ms = (m * 60_000) + (s * 1_000) + milli;
        return true;
    }

    private async Task SaveAsync()
    {
        if (SelectedTrack == null) return;
        if (!TryParseLapTimeMs(LapTimeText, out var ms)) return;

        int? kart = null;
        if (int.TryParse(KartNumberText, out var k)) kart = k;

        var entry = new LapTimeEntry
        {
            Id = _editingEntryId,
            TrackId = SelectedTrack.Id,
            TrackName = SelectedTrack.Name,
            Date = SelectedDate,
            TimeMs = ms,
            TimeText = LapTimeText.Trim(),
            Environment = Environment,
            KartNumber = kart
        };

        if (IsEditMode)
        {
            await _store.UpdateLapTimeAsync(entry);
            await Shell.Current.GoToAsync("//times");
            return;
        }

        await _store.AddLapTimeAsync(entry);

        var nav = new Dictionary<string, object>
        {
            ["entry"] = entry
        };
        await Shell.Current.GoToAsync(nameof(SuccessPage), true, nav);

        LapTimeText = "";
        KartNumberText = "";
        SelectedDate = DateTime.Today;
        SelectedTrack = null;
        _editingEntryId = null;
        OnPropertyChanged(nameof(IsEditMode));
        OnPropertyChanged(nameof(PageTitle));

        ApplyUserDefaults();

        if (SelectedTrack == null && Tracks.Any())
            SelectedTrack = Tracks.First();

        ValidateAll();
    }

    public async Task CancelAsync()
    {
        if (IsEditMode)
        {
            _editingEntryId = null;
            OnPropertyChanged(nameof(IsEditMode));
            OnPropertyChanged(nameof(PageTitle));
            await GoToTimesAsync();
            return;
        }

        await GoToTimesAsync();
    }

    private static async Task GoToTimesAsync()
    {
        await Shell.Current.GoToAsync("//times", true);

        if (Shell.Current.CurrentItem?.Route == "times")
            return;

        var timesItem = Shell.Current.Items.FirstOrDefault(item => item.Route == "times");
        if (timesItem != null)
            Shell.Current.CurrentItem = timesItem;
    }
}
