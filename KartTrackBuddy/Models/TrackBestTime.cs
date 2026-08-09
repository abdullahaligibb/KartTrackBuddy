namespace KartTrackBuddy.Models;

public class TrackBestTime
{
    public string TrackName { get; set; } = "";

    public string BestTimeText { get; set; } = "Noch keine Zeit";

    public DateTime? BestDate { get; set; }

    public bool HasTime { get; set; }
}
