using KartTrackBuddy.Models;
using KartTrackBuddy.Services;

namespace KartTrackBuddy.Tests;

public class AddTrackTests : IDisposable
{
    private readonly string _testDataDirectory;

    public AddTrackTests()
    {
        _testDataDirectory = Path.Combine(Path.GetTempPath(), "KartTrackBuddy.Tests", Guid.NewGuid().ToString("N"));
    }

    // Positiver Test: Eine neue Strecke mit gültigem Namen wird gespeichert.
    [Fact]
    public async Task AddTrack_WithValidName_SavesTrack()
    {
        var store = new JsonDataStore(_testDataDirectory);

        await store.AddTrackAsync(new Track { Name = "Testbahn Graz" });

        var tracks = await store.GetTracksAsync();
        Assert.Contains(tracks, t => t.Name == "Testbahn Graz");
    }

    // Negativer Test: Ein leerer Streckenname wird abgelehnt (keine Speicherung).
    [Fact]
    public async Task AddTrack_WithEmptyName_IsRejected()
    {
        var store = new JsonDataStore(_testDataDirectory);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => store.AddTrackAsync(new Track { Name = "" }));

        var tracks = await store.GetTracksAsync();
        Assert.DoesNotContain(tracks, t => string.IsNullOrWhiteSpace(t.Name));
    }

    // Negativer Test: Ein doppelter Streckenname wird abgelehnt (Groß-/Kleinschreibung ignoriert).
    [Fact]
    public async Task AddTrack_WithDuplicateName_IsRejected()
    {
        var store = new JsonDataStore(_testDataDirectory);

        // "Nürburgring" ist bereits als Standard-Strecke vorhanden.
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => store.AddTrackAsync(new Track { Name = "nürburgring" }));

        var tracks = await store.GetTracksAsync();
        Assert.Single(tracks, t => string.Equals(t.Name, "Nürburgring", StringComparison.OrdinalIgnoreCase));
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDataDirectory))
            Directory.Delete(_testDataDirectory, true);
    }
}
