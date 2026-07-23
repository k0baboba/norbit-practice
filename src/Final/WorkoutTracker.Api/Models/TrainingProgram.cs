using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Api.Models;

/// <summary>
/// Тренировочная программа, объединяющая набор упражнений
/// (например, «Силовая тренировка», «Бег», «Йога»).
/// </summary>
public class TrainingProgram
{
    /// <summary>Уникальный идентификатор программы.</summary>
    public int Id { get; set; }

    /// <summary>Название программы, например «Функциональный тренинг».</summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Тип программы, например «Силовая», «Кардио», «Растяжка».</summary>
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty;

    /// <summary>Признак того, что программа используется в текущий момент.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Упражнения, входящие в программу (навигационное свойство).</summary>
    public List<Exercise> Exercises { get; set; } = new();
}
