using SQLite;

namespace YourProjectName.Models;

[Table("Shows")]
public class Show
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public int TotalEpisodes { get; set; }
    public string Platform { get; set; } = string.Empty;

    [Indexed]
    public int GenreId { get; set; }
}
