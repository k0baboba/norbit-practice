using Microsoft.EntityFrameworkCore;

namespace DatabaseFromCode;

/// <summary>
/// Контекст Entity Framework Core для базы GameLibrary.
/// </summary>
public class GameLibraryContext : DbContext
{
    private readonly string _connectionString;

    /// <summary>
    /// Создаёт контекст.
    /// </summary>
    /// <param name="connectionString">Строка подключения к базе данных.</param>
    public GameLibraryContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>
    /// Набор жанров.
    /// </summary>
    public DbSet<Genre> Genres => Set<Genre>();

    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(_connectionString);
    }
}

/// <summary>
/// Те же CRUD-операции над жанрами, но средствами Entity Framework Core:
/// SQL-запросы формирует сама ORM.
/// </summary>
public class EfGenreRepository
{
    private readonly string _connectionString;

    /// <summary>
    /// Создаёт репозиторий.
    /// </summary>
    /// <param name="connectionString">Строка подключения к базе данных.</param>
    public EfGenreRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>
    /// Добавляет жанр.
    /// </summary>
    /// <param name="name">Название жанра.</param>
    /// <returns>Идентификатор созданной записи.</returns>
    public int Create(string name)
    {
        using var db = new GameLibraryContext(_connectionString);

        var genre = new Genre { Name = name };
        db.Genres.Add(genre);
        db.SaveChanges();

        return genre.GenreId;
    }

    /// <summary>
    /// Возвращает все жанры.
    /// </summary>
    /// <returns>Список жанров.</returns>
    public List<Genre> ReadAll()
    {
        using var db = new GameLibraryContext(_connectionString);
        return db.Genres.AsNoTracking().OrderBy(genre => genre.GenreId).ToList();
    }

    /// <summary>
    /// Возвращает жанр по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор жанра.</param>
    /// <returns>Найденный жанр или null.</returns>
    public Genre? ReadById(int id)
    {
        using var db = new GameLibraryContext(_connectionString);
        return db.Genres.AsNoTracking().FirstOrDefault(genre => genre.GenreId == id);
    }

    /// <summary>
    /// Изменяет название жанра.
    /// </summary>
    /// <param name="id">Идентификатор жанра.</param>
    /// <param name="newName">Новое название.</param>
    /// <returns>Значение true, если запись найдена и изменена.</returns>
    public bool Update(int id, string newName)
    {
        using var db = new GameLibraryContext(_connectionString);

        var genre = db.Genres.FirstOrDefault(item => item.GenreId == id);
        if (genre is null)
        {
            return false;
        }

        genre.Name = newName;
        db.SaveChanges();
        return true;
    }

    /// <summary>
    /// Удаляет жанр.
    /// </summary>
    /// <param name="id">Идентификатор жанра.</param>
    /// <returns>Значение true, если запись найдена и удалена.</returns>
    public bool Delete(int id)
    {
        using var db = new GameLibraryContext(_connectionString);

        var genre = db.Genres.FirstOrDefault(item => item.GenreId == id);
        if (genre is null)
        {
            return false;
        }

        db.Genres.Remove(genre);
        db.SaveChanges();
        return true;
    }
}
