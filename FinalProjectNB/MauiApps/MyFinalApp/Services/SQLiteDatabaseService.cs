
using MyFinalApp.Models;
using SQLite;
using MyFinalApp;

namespace Services;

public class SQLiteDatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _connection;
    private readonly string _databasePath;
    private readonly SQLiteOpenFlags _flags;

    public SQLiteDatabaseService() : this(Constants.DatabasePath, Constants.Flags)
    {
    }

    public SQLiteDatabaseService(string databasePath, SQLiteOpenFlags flags = Constants.Flags)
    {
        _databasePath = databasePath;
        _flags = flags;
    }

    public async Task InitializeAsync()
    {
        if (_connection != null)
            return;

        _connection = new SQLiteAsyncConnection(_databasePath, _flags);

        await _connection.CreateTableAsync<User>();
        await _connection.CreateTableAsync<Genre>();
        await _connection.CreateTableAsync<Show>();
        await _connection.CreateTableAsync<WatchlistItem>();

        await SeedInitialDataAsync();
    }

    private async Task SeedInitialDataAsync()
    {
        if (_connection == null) return;

        var userCount = await _connection.Table<User>().CountAsync();
        if (userCount == 0)
        {
            await _connection.InsertAsync(new User
            {
                Username = "admin",
                Password = "123",
                Email = "admin@watchlist.com",
                IsAdmin = true
            });
        }

        var genreCount = await _connection.Table<Genre>().CountAsync();
        if (genreCount == 0)
        {
            var drama = new Genre { Name = "Drama" };
            var sciFi = new Genre { Name = "Sci-Fi" };
            var comedy = new Genre { Name = "Comedy" };

            await _connection.InsertAsync(drama);
            await _connection.InsertAsync(sciFi);
            await _connection.InsertAsync(comedy);

            await _connection.InsertAsync(new Show
            {
                Title = "Breaking Bad",
                Description = "A chemistry teacher diagnosed with cancer turns to manufacturing meth.",
                Platform = "Netflix",
                TotalEpisodes = 62,
                GenreId = drama.Id
            });

            await _connection.InsertAsync(new Show
            {
                Title = "Severance",
                Description = "Employees have their memories surgically divided between work and personal lives.",
                Platform = "Apple TV+",
                TotalEpisodes = 19,
                GenreId = sciFi.Id
            });
        }
    }

    public async Task<User?> GetUserAsync(string username)
    {
        await InitializeAsync();
        return await _connection!.Table<User>()
                                 .Where(u => u.Username.ToLower() == username.ToLower())
                                 .FirstOrDefaultAsync();
    }

    public async Task<User?> ValidateUserAsync(string username, string password)
    {
        await InitializeAsync();
        return await _connection!.Table<User>()
                                 .Where(u => u.Username.ToLower() == username.ToLower()
                                          && u.Password == password)
                                 .FirstOrDefaultAsync();
    }

    public async Task<bool> DoesUserExistAsync(string username)
    {
        await InitializeAsync();
        var count = await _connection!.Table<User>()
                                      .Where(u => u.Username.ToLower() == username.ToLower())
                                      .CountAsync();
        return count > 0;
    }

    public async Task<bool> RegisterUserAsync(User user)
    {
        await InitializeAsync();
        bool exists = await DoesUserExistAsync(user.Username);
        if (exists)
            return false;

        var result = await _connection!.InsertAsync(user);
        return result > 0;
    }

    public async Task<List<Genre>> GetGenresAsync()
    {
        await InitializeAsync();
        return await _connection!.Table<Genre>().ToListAsync();
    }

    public async Task<int> SaveGenreAsync(Genre genre)
    {
        await InitializeAsync();
        return genre.Id != 0
            ? await _connection!.UpdateAsync(genre)
            : await _connection!.InsertAsync(genre);
    }

    public async Task<int> DeleteGenreAsync(Genre genre)
    {
        await InitializeAsync();
        return await _connection!.DeleteAsync(genre);
    }

    public async Task<List<Show>> GetShowsAsync()
    {
        await InitializeAsync();
        return await _connection!.Table<Show>().ToListAsync();
    }

    public async Task<List<Show>> GetShowsByGenreAsync(int genreId)
    {
        await InitializeAsync();
        return await _connection!.Table<Show>()
                                 .Where(s => s.GenreId == genreId)
                                 .ToListAsync();
    }

    public async Task<Show?> GetShowByIdAsync(int id)
    {
        await InitializeAsync();
        return await _connection!.Table<Show>()
                                 .Where(s => s.Id == id)
                                 .FirstOrDefaultAsync();
    }

    public async Task<int> SaveShowAsync(Show show)
    {
        await InitializeAsync();
        return show.Id != 0
            ? await _connection!.UpdateAsync(show)
            : await _connection!.InsertAsync(show);
    }

    public async Task<int> DeleteShowAsync(Show show)
    {
        await InitializeAsync();
        await _connection!.Table<WatchlistItem>()
                          .Where(w => w.ShowId == show.Id)
                          .DeleteAsync();

        return await _connection!.DeleteAsync(show);
    }

    public async Task<List<WatchlistItem>> GetUserWatchlistAsync(int userId)
    {
        await InitializeAsync();
        return await _connection!.Table<WatchlistItem>()
                                 .Where(w => w.UserId == userId)
                                 .ToListAsync();
    }

    public async Task<int> SaveWatchlistItemAsync(WatchlistItem item)
    {
        await InitializeAsync();
        return item.Id != 0
            ? await _connection!.UpdateAsync(item)
            : await _connection!.InsertAsync(item);
    }

    public async Task<int> DeleteWatchlistItemAsync(WatchlistItem item)
    {
        await InitializeAsync();
        return await _connection!.DeleteAsync(item);
    }
}
