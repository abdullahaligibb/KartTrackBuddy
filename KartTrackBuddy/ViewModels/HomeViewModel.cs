using System.Collections.ObjectModel;
using KartTrackBuddy.Models;
using KartTrackBuddy.Services;

namespace KartTrackBuddy.ViewModels;

public class HomeViewModel : BaseViewModel
{
    private readonly IDataStore? _store;

    public Command GoAddCommand { get; }
    public Command GoTimesCommand { get; }
    public Command GoSettingsCommand { get; }

    public ObservableCollection<TrackBestTime> BestTimes { get; } = new();

    public HomeViewModel()
    {
        GoAddCommand = new Command(async () => await Shell.Current.GoToAsync("//addlap"));
        GoTimesCommand = new Command(async () => await Shell.Current.GoToAsync("//times"));
        GoSettingsCommand = new Command(async () => await Shell.Current.GoToAsync("//info"));
    }

    public HomeViewModel(IDataStore store) : this()
    {
        _store = store;
    }

    public async Task LoadBestTimesAsync()
    {
        BestTimes.Clear();

        if (_store == null)
            return;

        var tracks = await _store.GetTracksAsync() ?? new List<Track>();
        var laps = await _store.GetLapTimesAsync() ?? new List<LapTimeEntry>();

        // Schnellste Runde je Strecke (per TrackId gruppiert).
        var bestByTrackId = laps
            .Where(l => l.TimeMs > 0)
            .GroupBy(l => l.TrackId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(l => l.TimeMs).First(),
                StringComparer.OrdinalIgnoreCase);

        foreach (var track in tracks)
        {
            if (!bestByTrackId.TryGetValue(track.Id, out var best))
            {
                // Fallback: ältere Einträge ohne passende TrackId über den Namen zuordnen.
                best = laps
                    .Where(l => l.TimeMs > 0
                             && string.Equals(l.TrackName, track.Name, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(l => l.TimeMs)
                    .FirstOrDefault();
            }

            BestTimes.Add(best == null
                ? new TrackBestTime
                {
                    TrackName = track.Name,
                    HasTime = false,
                    BestTimeText = "Noch keine Zeit"
                }
                : new TrackBestTime
                {
                    TrackName = track.Name,
                    HasTime = true,
                    BestTimeText = FormatMs(best.TimeMs),
                    BestDate = best.Date
                });
        }
    }

    private static string FormatMs(int milliseconds)
    {
        var time = TimeSpan.FromMilliseconds(milliseconds);
        var minutes = (int)time.TotalMinutes;
        return $"{minutes}:{time.Seconds:00}.{time.Milliseconds / 10:00}";
    }
}
