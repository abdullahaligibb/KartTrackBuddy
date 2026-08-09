using System.Collections.ObjectModel;
using KartTrackBuddy.Models;
using KartTrackBuddy.Services;

namespace KartTrackBuddy.ViewModels;

public class MyTimesViewModel : BaseViewModel
{
    private readonly IDataStore _store;

    private List<LapTimeEntry> _allEntries = new();

    public ObservableCollection<string> Tracks { get; } = new();

    private string? _selectedTrackFilter;
    public string? SelectedTrackFilter
    {
        get => _selectedTrackFilter;
        set
        {
            _selectedTrackFilter = value;
            OnPropertyChanged();
            ApplyFilters();
        }
    }

    private DateTime _fromDate = DateTime.Today;
    public DateTime FromDate
    {
        get => _fromDate;
        set
        {
            _fromDate = value.Date;
            OnPropertyChanged();
            ApplyFilters();
        }
    }

    private bool _indoorOnly;
    public bool IndoorOnly
    {
        get => _indoorOnly;
        set
        {
            _indoorOnly = value;
            OnPropertyChanged();
            ApplyFilters();
        }
    }

    private ObservableCollection<LapTimeEntry> _entries = new();
    public ObservableCollection<LapTimeEntry> Entries
    {
        get => _entries;
        private set
        {
            _entries = value;
            OnPropertyChanged();
        }
    }

    public MyTimesViewModel(IDataStore store)
    {
        _store = store;
    }

    public async Task LoadAsync()
    {
        await LoadTracksAsync();
        await LoadLapTimesAsync();
        ApplyFilters();
    }

    private async Task LoadTracksAsync()
    {
        Tracks.Clear();
        var tracks = await _store.GetTracksAsync();
        foreach (var t in tracks)
            if (!string.IsNullOrWhiteSpace(t.Name))
                Tracks.Add(t.Name);
    }

    private async Task LoadLapTimesAsync()
    {
        var items = await _store.GetLapTimesAsync();
        _allEntries = items?.ToList() ?? new List<LapTimeEntry>();
    }

    private void ApplyFilters()
    {
        IEnumerable<LapTimeEntry> query = _allEntries;

        if (!string.IsNullOrWhiteSpace(SelectedTrackFilter))
            query = query.Where(e => string.Equals(e.TrackName, SelectedTrackFilter, StringComparison.OrdinalIgnoreCase));

        query = query.Where(e => e.Date.Date == FromDate.Date);

        if (IndoorOnly)
            query = query.Where(e => string.Equals(e.Environment, "Indoor", StringComparison.OrdinalIgnoreCase));

        var list = query
            .OrderBy(e => e.TimeMs)
            .ThenByDescending(e => e.Date)
            .ToList();

        Entries = new ObservableCollection<LapTimeEntry>(list);
    }
}
