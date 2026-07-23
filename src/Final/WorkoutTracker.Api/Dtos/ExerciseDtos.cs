using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Api.Dtos;

/// <summary>Данные упражнения, возвращаемые клиенту.</summary>
public class ExerciseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ProgramId { get; set; }
    public string? ProgramName { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>Данные для создания или изменения упражнения.</summary>
public class SaveExerciseRequest
{
    /// <summary>Название упражнения.</summary>
    [Required(ErrorMessage = "Название обязательно")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Идентификатор программы, к которой относится упражнение.</summary>
    [Required(ErrorMessage = "Программа обязательна")]
    public int ProgramId { get; set; }

    /// <summary>Активно ли упражнение в текущий момент.</summary>
    public bool IsActive { get; set; } = true;
}
