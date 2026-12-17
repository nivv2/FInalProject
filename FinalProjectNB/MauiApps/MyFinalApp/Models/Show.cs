namespace YourProjectName.Models;

public class Show
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int GenreId { get; set; }
    public int SeasonsCount { get; set; }
    public string Platform { get; set; } = string.Empty;
}
