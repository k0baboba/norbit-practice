using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DatabaseFromCode;

/// <summary>
/// Жанр игры. Класс используется и в ADO.NET-репозитории, и как сущность Entity Framework Core.
/// </summary>
[Table("Genres", Schema = "dbo")]
public class Genre
{
    /// <summary>
    /// Идентификатор жанра.
    /// </summary>
    [Key]
    public int GenreId { get; set; }

    /// <summary>
    /// Название жанра.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Возвращает текстовое представление жанра.
    /// </summary>
    /// <returns>Строка вида «[идентификатор] название».</returns>
    public override string ToString() => $"[{GenreId}] {Name}";
}
