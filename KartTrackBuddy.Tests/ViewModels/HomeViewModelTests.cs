using KartTrackBuddy.Models;
using KartTrackBuddy.Services;
using KartTrackBuddy.ViewModels;

namespace KartTrackBuddy.Tests.ViewModels;

public class HomeViewModelTests
{
    // Positiver Test: Bei mehreren Einträgen pro Strecke wird die schnellste Zeit gewählt.
    [Fact]
    public async Task BestTimes_MultipleEntries_ReturnsLowest()
    {
        var store = new FakeDataStore
        {
            Tracks =
            {
                new Track { Id = "nur", Name = "Nürburgring" }
            },
            LapTimes =
            {
                new LapTimeEntry { Id = "1", TrackId = "nur", TrackName = "Nürburgring", TimeMs = 60000 },
                new LapTimeEntry { Id = "2", TrackId = "nur", TrackName = "Nürburgring", TimeMs = 55000 },
                new LapTimeEntry { Id = "3", TrackId = "nur", TrackName = "Nürburgring", TimeMs = 58000 }
            }
        };
        var viewModel = new HomeViewModel(store);

        await viewModel.LoadBestTimesAsync();

        var nuerburgring = Assert.Single(viewModel.BestTimes, b => b.TrackName == "Nürburgring");
        Assert.True(nuerburgring.HasTime);
        Assert.Equal("0:55.00", nuerburgring.BestTimeText);
    }

    // Negativer Test: Ohne Einträge wird für jede Strecke der Platzhalter angezeigt.
    [Fact]
    public async Task BestTimes_NoEntries_ShowsPlaceholder()
    {
        var store = new FakeDataStore
        {
            Tracks =
            {
                new Track { Id = "nur", Name = "Nürburgring" },
                new Track { Id = "hoc", Name = "Hockenheimring" }
            }
        };
        var viewModel = new HomeViewModel(store);

        await viewModel.LoadBestTimesAsync();

        Assert.NotEmpty(viewModel.BestTimes);
        Assert.All(viewModel.BestTimes, b =>
        {
            Assert.False(b.HasTime);
            Assert.Equal("Noch keine Zeit", b.BestTimeText);
        });
    }

    private sealed class FakeDataStore : IDataStore
    {
        public List<Track> Tracks { get; } = new();
        public List<LapTimeEntry> LapTimes { get; } = new();

        public Task<List<Track>> GetTracksAsync() => Task.FromResult(Tracks);

        public Task<List<LapTimeEntry>> GetLapTimesAsync() => Task.FromResult(LapTimes);

        public Task<LapTimeEntry?> GetLapTimeByIdAsync(string id)
            => Task.FromResult(LapTimes.FirstOrDefault(l => l.Id == id));

        public Task AddLapTimeAsync(LapTimeEntry entry)
        {
            LapTimes.Add(entry);
            return Task.CompletedTask;
        }

        public Task UpdateLapTimeAsync(LapTimeEntry entry)
        {
            var existing = LapTimes.FirstOrDefault(l => l.Id == entry.Id);
            if (existing != null)
            {
                LapTimes.Remove(existing);
                LapTimes.Add(entry);
            }
            return Task.CompletedTask;
        }

        public Task AddTrackAsync(Track track)
        {
            Tracks.Add(track);
            return Task.CompletedTask;
        }
    }
}
