using System.Collections.ObjectModel;
using KartTrackBuddy.Models;
using KartTrackBuddy.Services;
using Microcharts;
using SkiaSharp;

namespace KartTrackBuddy.ViewModels;

public class StatisticsViewModel : BaseViewModel
{
    private static readonly SKColor LineColor = SKColor.Parse("#00AEEF");
    private readonly IDataStore _store;
    private List<LapTimeEntry> _lapTimes = new();

    public ObservableCollection<string> Tracks { get; } = new();

    private string? _selectedTrack;
    public string? SelectedTrack
    {
        get => _selectedTrack;
        set
        {
            if (_selectedTrack == value) return;
            _selectedTrack = value;
            OnPropertyChanged();
            ApplyFilter();
        }
    }

    private ChartEntry[] _chartEntries = [];
    public ChartEntry[] ChartEntries
    {
        get => _chartEntries;
        private set
        {
            _chartEntries = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasChartData));
            OnPropertyChanged(nameof(HasNoChartData));
            OnPropertyChanged(nameof(LineChart));
        }
    }

    public bool HasChartData => ChartEntries.Length > 0;
    public bool HasNoChartData => !HasChartData;

    public LineChart LineChart => new()
    {
        Entries = ChartEntries,
        LabelTextSize = 28,
        LineSize = 6,
        PointSize = 14,
        BackgroundColor = SKColors.Transparent,
        LabelColor = SKColors.White,
        ValueLabelOrientation = Orientation.Horizontal,
        LabelOrientation = Orientation.Horizontal
    };

    public StatisticsViewModel(IDataStore store)
    {
        _store = store;
    }

    public async Task LoadChartDataAsync()
    {
        var tracks = await _store.GetTracksAsync();
        var lapTimes = await _store.GetLapTimesAsync();

        _lapTimes = lapTimes ?? new List<LapTimeEntry>();

        Tracks.Clear();
        foreach (var trackName in BuildTrackList(tracks, _lapTimes))
            Tracks.Add(trackName);

        if (string.IsNullOrWhiteSpace(SelectedTrack) || !Tracks.Contains(SelectedTrack))
            SelectedTrack = Tracks.FirstOrDefault();
        else
            ApplyFilter();
    }

    private static IEnumerable<string> BuildTrackList(IEnumerable<Track>? tracks, IEnumerable<LapTimeEntry> lapTimes)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (tracks != null)
        {
            foreach (var track in tracks)
            {
                if (!string.IsNullOrWhiteSpace(track.Name))
                    names.Add(track.Name.Trim());
            }
        }

        foreach (var lapTime in lapTimes)
        {
            if (!string.IsNullOrWhiteSpace(lapTime.TrackName))
                names.Add(lapTime.TrackName.Trim());
        }

        return names.OrderBy(name => name);
    }

    private void ApplyFilter()
    {
        ChartEntries = BuildChartEntries(_lapTimes, SelectedTrack);
    }

    public static ChartEntry[] BuildChartEntries(IEnumerable<LapTimeEntry> lapTimes, string? selectedTrack)
    {
        if (string.IsNullOrWhiteSpace(selectedTrack))
            return [];

        return lapTimes
            .Where(entry => string.Equals(entry.TrackName, selectedTrack, StringComparison.OrdinalIgnoreCase))
            .OrderBy(entry => entry.Date)
            .ThenBy(entry => entry.TimeMs)
            .Select(entry =>
            {
                var seconds = entry.TimeMs / 1000f;

                return new ChartEntry(seconds)
                {
                    Label = entry.Date.ToString("dd.MM"),
                    ValueLabel = seconds.ToString("0.00"),
                    Color = LineColor,
                    TextColor = SKColors.White,
                    ValueLabelColor = SKColors.White
                };
            })
            .ToArray();
    }
}
