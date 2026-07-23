using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DatabaseFromCode;

// используется и в ADO.NET-репозитории, и как сущность EF Core
[Table("Genres", Schema = "dbo")]
public class Genre
{
    [Key]
    public int GenreId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public override string ToString() => $"[{GenreId}] {Name}";
}
