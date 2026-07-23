using Microsoft.EntityFrameworkCore;

namespace DatabaseFromCode;

public class GameLibraryContext : DbContext
{
    private readonly string _connectionString;

    public GameLibraryContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(_connectionString);
    }
}

// Те же операции, что и в ADO.NET-репозитории, но SQL за нас пишет EF Core.
public class EfGenreRepository
{
    private readonly string _connectionString;

    public EfGenreRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int Create(string name)
    {
        using var db = new GameLibraryContext(_connectionString);

        var genre = new Genre { Name = name };
        db.Genres.Add(genre);
        db.SaveChanges();

        return genre.GenreId;
    }

    public List<Genre> ReadAll()
    {
        using var db = new GameLibraryContext(_connectionString);
        return db.Genres.AsNoTracking().OrderBy(g => g.GenreId).ToList();
    }

    public Genre? ReadById(int id)
    {
        using var db = new GameLibraryContext(_connectionString);
        return db.Genres.AsNoTracking().FirstOrDefault(g => g.GenreId == id);
    }

    public bool Update(int id, string newName)
    {
        using var db = new GameLibraryContext(_connectionString);

        var genre = db.Genres.FirstOrDefault(g => g.GenreId == id);
        if (genre is null)
        {
            return false;
        }

        genre.Name = newName;
        db.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        using var db = new GameLibraryContext(_connectionString);

        var genre = db.Genres.FirstOrDefault(g => g.GenreId == id);
        if (genre is null)
        {
            return false;
        }

        db.Genres.Remove(genre);
        db.SaveChanges();
        return true;
    }
}
