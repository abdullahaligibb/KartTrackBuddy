using KartTrackBuddy.Models;
using KartTrackBuddy.Services;
using KartTrackBuddy.ViewModels;

namespace KartTrackBuddy.Tests;

public class StatisticsViewModelTests
{
    [Fact]
    public async Task ChartData_WithEntries_ReturnsCorrectOrder()
    {
        var store = new FakeDataStore(
            [new Track { Id = "hoc", Name = "Hockenheimring" }],
            [
                CreateEntry("Hockenheimring", new DateTime(2026, 1, 5), 65000),
                CreateEntry("Hockenheimring", new DateTime(2026, 1, 1), 62000),
                CreateEntry("Hockenheimring", new DateTime(2026, 1, 3), 61000),
                CreateEntry("Hockenheimring", new DateTime(2026, 1, 2), 63500),
                CreateEntry("Hockenheimring", new DateTime(2026, 1, 4), 60000)
            ]);
        var viewModel = new StatisticsViewModel(store);

        await viewModel.LoadChartDataAsync();

        Assert.Equal(["01.01", "02.01", "03.01", "04.01", "05.01"], viewModel.ChartEntries.Select(entry => entry.Label));
        Assert.Equal([62f, 63.5f, 61f, 60f, 65f], viewModel.ChartEntries.Select(entry => entry.Value));
    }

    [Fact]
    public async Task ChartData_WithNoEntries_ReturnsEmptyArray()
    {
        var store = new FakeDataStore(
            [
                new Track { Id = "hoc", Name = "Hockenheimring" },
                new Track { Id = "nur", Name = "Nürburgring" }
            ],
            [CreateEntry("Hockenheimring", new DateTime(2026, 1, 5), 65000)]);
        var viewModel = new StatisticsViewModel(store)
        {
            SelectedTrack = "Nürburgring"
        };

        await viewModel.LoadChartDataAsync();

        Assert.Empty(viewModel.ChartEntries);
        Assert.True(viewModel.HasNoChartData);
    }

    private static LapTimeEntry CreateEntry(string trackName, DateTime date, int timeMs)
        => new()
        {
            TrackName = trackName,
            Date = date,
            TimeMs = timeMs,
            TimeText = $"{timeMs / 1000.0:0.000}",
            Environment = "Indoor"
        };

    private sealed class FakeDataStore : IDataStore
    {
        private readonly List<Track> _tracks;
        private readonly List<LapTimeEntry> _lapTimes;

        public FakeDataStore(List<Track> tracks, List<LapTimeEntry> lapTimes)
        {
            _tracks = tracks;
            _lapTimes = lapTimes;
        }

        public Task<List<Track>> GetTracksAsync()
            => Task.FromResult(_tracks);

        public Task<List<LapTimeEntry>> GetLapTimesAsync()
            => Task.FromResult(_lapTimes);

        public Task<LapTimeEntry?> GetLapTimeByIdAsync(string id)
            => Task.FromResult<LapTimeEntry?>(null);

        public Task AddLapTimeAsync(LapTimeEntry entry)
            => Task.CompletedTask;

        public Task UpdateLapTimeAsync(LapTimeEntry entry)
            => Task.CompletedTask;

        public Task AddTrackAsync(Track track)
        {
            _tracks.Add(track);
            return Task.CompletedTask;
        }
    }
}
