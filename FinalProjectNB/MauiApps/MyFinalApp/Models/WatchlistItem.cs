namespace YourProjectName.Models;

public class WatchlistItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Platform { get; set; } = string.Empty; // e.g. Netflix, Disney+

    public string Genre { get; set; } = string.Empty;

    public bool IsWatched { get; set; }

    // Optional helper property just like your teacher's WatchedStatusText:
    public string WatchedStatusText => IsWatched ? "Watched" :"Not Watched";
}
