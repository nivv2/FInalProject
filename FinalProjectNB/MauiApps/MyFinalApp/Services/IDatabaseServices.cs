using MyFinalApp.Models;

namespace Services;

public interface IDatabaseService
{
    Task InitializeAsync();

    Task<User?> GetUserAsync(string username);
    Task<User?> ValidateUserAsync(string username, string password);
    Task<bool> DoesUserExistAsync(string username);
    Task<bool> RegisterUserAsync(User user);

    Task<List<Genre>> GetGenresAsync();
    Task<int> SaveGenreAsync(Genre genre);
    Task<int> DeleteGenreAsync(Genre genre);

    Task<List<Show>> GetShowsAsync();
    Task<List<Show>> GetShowsByGenreAsync(int genreId);
    Task<Show?> GetShowByIdAsync(int id);
    Task<int> SaveShowAsync(Show show);
    Task<int> DeleteShowAsync(Show show);

    Task<List<WatchlistItem>> GetUserWatchlistAsync(int userId);
    Task<int> SaveWatchlistItemAsync(WatchlistItem item);
    Task<int> DeleteWatchlistItemAsync(WatchlistItem item);
}
