using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Api.Models;

/// <summary>
/// Упражнение, относящееся к конкретной тренировочной программе
/// (например, «Приседания со штангой»).
/// </summary>
public class Exercise
{
    /// <summary>Уникальный идентификатор упражнения.</summary>
    public int Id { get; set; }

    /// <summary>Название упражнения.</summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Идентификатор программы, к которой относится упражнение.</summary>
    public int ProgramId { get; set; }

    /// <summary>Навигационное свойство на программу.</summary>
    public TrainingProgram? Program { get; set; }

    /// <summary>Признак того, что упражнение используется в текущий момент.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Активности (факты выполнения) по данному упражнению.</summary>
    public List<Activity> Activities { get; set; } = new();
}
