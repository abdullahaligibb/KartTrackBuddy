namespace KartTrackBuddy.Services;

public interface ICsvExportService
{
    Task<string?> ExportAsync();
}
