using Microsoft.Data.SqlClient;

namespace DatabaseFromCode;

/// <summary>
/// CRUD-операции над таблицей Genres средствами ADO.NET.
/// Значения передаются параметрами, а не склейкой строк, чтобы исключить SQL-инъекции.
/// </summary>
public class AdoNetGenreRepository
{
    private readonly string _connectionString;

    /// <summary>
    /// Создаёт репозиторий.
    /// </summary>
    /// <param name="connectionString">Строка подключения к базе данных.</param>
    public AdoNetGenreRepository(string connectionString)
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
        const string sql = @"
            INSERT INTO dbo.Genres (Name)
            OUTPUT INSERTED.GenreId
            VALUES (@name);";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@name", name);

        connection.Open();
        return (int)command.ExecuteScalar();
    }

    /// <summary>
    /// Возвращает все жанры.
    /// </summary>
    /// <returns>Список жанров.</returns>
    public List<Genre> ReadAll()
    {
        const string sql = "SELECT GenreId, Name FROM dbo.Genres ORDER BY GenreId;";

        var result = new List<Genre>();

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        connection.Open();
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new Genre
            {
                GenreId = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return result;
    }

    /// <summary>
    /// Возвращает жанр по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор жанра.</param>
    /// <returns>Найденный жанр или null.</returns>
    public Genre? ReadById(int id)
    {
        const string sql = "SELECT GenreId, Name FROM dbo.Genres WHERE GenreId = @id;";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        connection.Open();
        using var reader = command.ExecuteReader();

        if (!reader.Read())
        {
            return null;
        }

        return new Genre
        {
            GenreId = reader.GetInt32(0),
            Name = reader.GetString(1)
        };
    }

    /// <summary>
    /// Изменяет название жанра.
    /// </summary>
    /// <param name="id">Идентификатор жанра.</param>
    /// <param name="newName">Новое название.</param>
    /// <returns>Количество изменённых строк.</returns>
    public int Update(int id, string newName)
    {
        const string sql = "UPDATE dbo.Genres SET Name = @name WHERE GenreId = @id;";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@name", newName);
        command.Parameters.AddWithValue("@id", id);

        connection.Open();
        return command.ExecuteNonQuery();
    }

    /// <summary>
    /// Удаляет жанр.
    /// </summary>
    /// <param name="id">Идентификатор жанра.</param>
    /// <returns>Количество удалённых строк.</returns>
    public int Delete(int id)
    {
        const string sql = "DELETE FROM dbo.Genres WHERE GenreId = @id;";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        connection.Open();
        return command.ExecuteNonQuery();
    }
}
