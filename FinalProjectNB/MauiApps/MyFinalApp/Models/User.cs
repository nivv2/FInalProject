namespace MyFinalApp.Models;

using SQLite;

[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Unique]
    public string Username { get; set; } = string.Empty;

    [NotNull, Unique]
    public string Email { get; set; } = string.Empty;

    [NotNull]
    public string Password { get; set; } = string.Empty;

    [NotNull]
    public bool IsAdmin { get; set; }
}
