using System.Text.Json;
using KartTrackBuddy.Models;
using Microsoft.Maui.Storage;

namespace KartTrackBuddy.Services;

public class JsonDataStore : IDataStore
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private readonly string _tracksPath;
    private readonly string _lapsPath;

    private List<Track> _tracks = new();
    private List<LapTimeEntry> _laps = new();

    public JsonDataStore()
        : this(FileSystem.AppDataDirectory)
    {
    }

    public JsonDataStore(string dataDirectory)
    {
        var dir = dataDirectory;
        Directory.CreateDirectory(dir);
        _tracksPath = Path.Combine(dir, "tracks.json");
        _lapsPath = Path.Combine(dir, "laptimes.json");

        _tracks = LoadFile<List<Track>>(_tracksPath) ?? SeedTracks();
        _laps = LoadFile<List<LapTimeEntry>>(_lapsPath) ?? new List<LapTimeEntry>();

        SaveFile(_tracksPath, _tracks);
        SaveFile(_lapsPath, _laps);
    }

    public Task<List<Track>> GetTracksAsync()
        => Task.FromResult(_tracks.OrderBy(t => t.Name).ToList());

    public Task<List<LapTimeEntry>> GetLapTimesAsync()
        => Task.FromResult(_laps.OrderByDescending(e => e.Date).ToList());

    public Task<LapTimeEntry?> GetLapTimeByIdAsync(string id)
        => Task.FromResult(_laps.FirstOrDefault(e => e.Id == id));

    public Task AddLapTimeAsync(LapTimeEntry entry)
    {
        entry.Id ??= Guid.NewGuid().ToString("N");
        entry.TimeText = string.IsNullOrWhiteSpace(entry.TimeText) ? FormatMs(entry.TimeMs) : entry.TimeText;

        _laps.Add(entry);
        SaveFile(_lapsPath, _laps);
        return Task.CompletedTask;
    }

    public Task UpdateLapTimeAsync(LapTimeEntry entry)
    {
        if (string.IsNullOrWhiteSpace(entry.Id))
            return Task.CompletedTask;

        var existing = _laps.FindIndex(e => e.Id == entry.Id);
        if (existing < 0)
            return Task.CompletedTask;

        entry.TimeText = string.IsNullOrWhiteSpace(entry.TimeText) ? FormatMs(entry.TimeMs) : entry.TimeText;
        _laps[existing] = entry;
        SaveFile(_lapsPath, _laps);
        return Task.CompletedTask;
    }

    public Task AddTrackAsync(Track track)
    {
        if (string.IsNullOrWhiteSpace(track.Name))
            throw new InvalidOperationException("Der Streckenname darf nicht leer sein.");

        var duplicate = _tracks.Any(t => string.Equals(t.Name, track.Name, StringComparison.OrdinalIgnoreCase));
        if (duplicate)
            throw new InvalidOperationException($"Eine Strecke mit dem Namen \"{track.Name}\" existiert bereits.");

        track.Id ??= Guid.NewGuid().ToString();
        _tracks.Add(track);
        SaveFile(_tracksPath, _tracks);
        return Task.CompletedTask;
    }

    private static T? LoadFile<T>(string path)
    {
        try
        {
            if (!File.Exists(path)) return default;
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, JsonOpts);
        }
        catch
        {
            return default;
        }
    }

    private static void SaveFile<T>(string path, T data)
    {
        try
        {
            var json = JsonSerializer.Serialize(data, JsonOpts);
            File.WriteAllText(path, json);
        }
        catch
        {
        }
    }

    private static List<Track> SeedTracks() => new()
    {
        new Track { Id = "nur", Name = "Nürburgring" },
        new Track { Id = "hoc", Name = "Hockenheimring" },
        new Track { Id = "sac", Name = "Sachsenring" },
        new Track { Id = "lau", Name = "Lausitzring" },
    };

    private static string FormatMs(int ms)
    {
        var minutes = ms / 60000;
        var seconds = (ms % 60000) / 1000;
        var centiseconds = (ms % 1000) / 10;
        return $"{minutes}:{seconds:00}.{centiseconds:00}";
    }
}
