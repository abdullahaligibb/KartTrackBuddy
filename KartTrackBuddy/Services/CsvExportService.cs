using System.Text;
using Microsoft.Maui.Storage;

namespace KartTrackBuddy.Services;

public class CsvExportService : ICsvExportService
{
    private const string Header = "Strecke;Datum;Zeit;Umgebung;Kart-Nr.";
    private readonly IDataStore _dataStore;

    public CsvExportService(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public async Task<string?> ExportAsync()
    {
        var lapTimes = await _dataStore.GetLapTimesAsync();

        if (lapTimes.Count == 0)
            return null;

        var content = new StringBuilder();
        content.AppendLine(Header);

        foreach (var lapTime in lapTimes)
        {
            content.AppendLine(string.Join(";", new[]
            {
                Escape(lapTime.TrackName),
                Escape(lapTime.Date.ToString("dd.MM.yyyy")),
                Escape(lapTime.TimeText),
                Escape(lapTime.Environment),
                Escape(lapTime.KartNumber?.ToString() ?? "")
            }));
        }

        var fileName = $"KartTrackBuddy_Export_{DateTime.Today:yyyy-MM-dd}.csv";
        var path = Path.Combine(FileSystem.CacheDirectory, fileName);

        await File.WriteAllTextAsync(path, content.ToString(), Encoding.UTF8);

        return path;
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return "";

        if (!RequiresEscaping(value))
            return value;

        return $"\"{value.Replace("\"", "\"\"")}\"";
    }

    private static bool RequiresEscaping(string value)
        => value.Contains(';') || value.Contains('"') || value.Contains('\r') || value.Contains('\n');
}
