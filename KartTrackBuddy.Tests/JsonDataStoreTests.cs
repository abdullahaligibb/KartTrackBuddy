using KartTrackBuddy.Models;
using KartTrackBuddy.Services;

namespace KartTrackBuddy.Tests;

public class JsonDataStoreTests : IDisposable
{
    private readonly string _testDataDirectory;

    public JsonDataStoreTests()
    {
        _testDataDirectory = Path.Combine(Path.GetTempPath(), "KartTrackBuddy.Tests", Guid.NewGuid().ToString("N"));
    }

    [Fact]
    public async Task UpdateLapTime_WithValidData_UpdatesEntry()
    {
        var store = new JsonDataStore(_testDataDirectory);
        var entry = new LapTimeEntry
        {
            Id = "lap-1",
            TrackId = "hoc",
            TrackName = "Hockenheimring",
            Date = new DateTime(2026, 6, 10),
            TimeMs = 55000,
            TimeText = "0:55.00",
            Environment = "Indoor",
            KartNumber = 7
        };

        await store.AddLapTimeAsync(entry);

        await store.UpdateLapTimeAsync(new LapTimeEntry
        {
            Id = "lap-1",
            TrackId = "hoc",
            TrackName = "Hockenheimring",
            Date = new DateTime(2026, 6, 10),
            TimeMs = 52000,
            TimeText = "0:52.00",
            Environment = "Outdoor",
            KartNumber = 9
        });

        var updated = await store.GetLapTimeByIdAsync("lap-1");
        var allEntries = await store.GetLapTimesAsync();

        Assert.NotNull(updated);
        Assert.Equal("lap-1", updated.Id);
        Assert.Equal(52000, updated.TimeMs);
        Assert.Equal("0:52.00", updated.TimeText);
        Assert.Equal("Outdoor", updated.Environment);
        Assert.Equal(9, updated.KartNumber);
        Assert.Single(allEntries);
    }

    [Fact]
    public async Task UpdateLapTime_WithUnknownId_DoesNotChangeExistingEntries()
    {
        var store = new JsonDataStore(_testDataDirectory);
        var entry = new LapTimeEntry
        {
            Id = "lap-1",
            TrackId = "hoc",
            TrackName = "Hockenheimring",
            Date = new DateTime(2026, 6, 10),
            TimeMs = 55000,
            TimeText = "0:55.00",
            Environment = "Indoor",
            KartNumber = 7
        };

        await store.AddLapTimeAsync(entry);

        await store.UpdateLapTimeAsync(new LapTimeEntry
        {
            Id = "does-not-exist",
            TrackId = "hoc",
            TrackName = "Hockenheimring",
            Date = new DateTime(2026, 6, 10),
            TimeMs = 52000,
            TimeText = "0:52.00",
            Environment = "Outdoor",
            KartNumber = 9
        });

        var unchanged = await store.GetLapTimeByIdAsync("lap-1");
        var missing = await store.GetLapTimeByIdAsync("does-not-exist");
        var allEntries = await store.GetLapTimesAsync();

        Assert.NotNull(unchanged);
        Assert.Null(missing);
        Assert.Equal(55000, unchanged.TimeMs);
        Assert.Equal("0:55.00", unchanged.TimeText);
        Assert.Equal("Indoor", unchanged.Environment);
        Assert.Equal(7, unchanged.KartNumber);
        Assert.Single(allEntries);
    }

    [Fact]
    public async Task DeleteLapTime_WithExistingId_RemovesEntry()
    {
        var store = new JsonDataStore(_testDataDirectory);
        var entry = new LapTimeEntry
        {
            Id = "lap-1",
            TrackId = "hoc",
            TrackName = "Hockenheimring",
            Date = new DateTime(2026, 6, 10),
            TimeMs = 55000,
            TimeText = "0:55.00",
            Environment = "Indoor",
            KartNumber = 7
        };

        await store.AddLapTimeAsync(entry);

        await store.DeleteLapTimeAsync("lap-1");

        var deleted = await store.GetLapTimeByIdAsync("lap-1");
        var allEntries = await store.GetLapTimesAsync();

        Assert.Null(deleted);
        Assert.Empty(allEntries);
    }

    [Fact]
    public async Task DeleteLapTime_WithUnknownId_DoesNotChangeExistingEntries()
    {
        var store = new JsonDataStore(_testDataDirectory);
        var entry = new LapTimeEntry
        {
            Id = "lap-1",
            TrackId = "hoc",
            TrackName = "Hockenheimring",
            Date = new DateTime(2026, 6, 10),
            TimeMs = 55000,
            TimeText = "0:55.00",
            Environment = "Indoor",
            KartNumber = 7
        };

        await store.AddLapTimeAsync(entry);

        await store.DeleteLapTimeAsync("does-not-exist");

        var unchanged = await store.GetLapTimeByIdAsync("lap-1");
        var allEntries = await store.GetLapTimesAsync();

        Assert.NotNull(unchanged);
        Assert.Equal("lap-1", unchanged.Id);
        Assert.Equal(55000, unchanged.TimeMs);
        Assert.Equal("0:55.00", unchanged.TimeText);
        Assert.Single(allEntries);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDataDirectory))
            Directory.Delete(_testDataDirectory, true);
    }
}
