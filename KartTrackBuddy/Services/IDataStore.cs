using KartTrackBuddy.Models;

namespace KartTrackBuddy.Services;

public interface IDataStore
{
    Task<List<Track>> GetTracksAsync();
    Task<List<LapTimeEntry>> GetLapTimesAsync();
    Task<LapTimeEntry?> GetLapTimeByIdAsync(string id);
    Task AddLapTimeAsync(LapTimeEntry entry);
    Task UpdateLapTimeAsync(LapTimeEntry entry);
    Task AddTrackAsync(Track track);
}
