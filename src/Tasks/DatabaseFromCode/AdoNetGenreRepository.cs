using Microsoft.Data.SqlClient;

namespace DatabaseFromCode;

// CRUD над таблицей Genres через ADO.NET.
// Значения передаём параметрами, а не склейкой строк, иначе будет SQL-инъекция.
public class AdoNetGenreRepository
{
    private readonly string _connectionString;

    public AdoNetGenreRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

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
