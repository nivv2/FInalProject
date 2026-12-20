using SQLite;

namespace YourProjectName.Models;

[Table("Genres")]
public class Genre
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Unique]
    public string Name { get; set; } = string.Empty;
}
