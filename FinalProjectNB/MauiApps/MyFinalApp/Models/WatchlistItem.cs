using System.ComponentModel.DataAnnotations.Schema;
using SQLite;

namespace MyFinalApp.Models;

[Table("Watchlist")]
public class WatchlistItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public int UserId { get; set; }
    [NotNull]
    public int ShowId { get; set; }

    [NotNull]
    public string Status { get; set; }

    public int EpisodesWatched { get; set; }

    public int? Rating { get; set; }



}
