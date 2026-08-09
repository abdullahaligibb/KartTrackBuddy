namespace KartTrackBuddy.Models;

public class Track
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
}
