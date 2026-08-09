namespace KartTrackBuddy.Models;

public class LapTimeEntry
{
    public string? Id { get; set; }

    public string TrackId { get; set; } = "";
    public string TrackName { get; set; } = "";

    public DateTime Date { get; set; } = DateTime.Today;

    public int TimeMs { get; set; }
    public string TimeText { get; set; } = "";

    public string Environment { get; set; } = "Indoor";

    public int? KartNumber { get; set; }
}
