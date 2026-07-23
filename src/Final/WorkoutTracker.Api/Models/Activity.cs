using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Api.Models;

/// <summary>
/// Факт выполненной активности (тренировки) по конкретному упражнению.
/// </summary>
public class Activity
{
    /// <summary>Уникальный идентификатор активности.</summary>
    public int Id { get; set; }

    /// <summary>Дата активности (без учёта времени).</summary>
    public DateOnly Date { get; set; }

    /// <summary>Количество затраченных минут (от 1 до 1440).</summary>
    public int Minutes { get; set; }

    /// <summary>Примечание, например «Самочувствие хорошее, вес 50 кг».</summary>
    [MaxLength(500)]
    public string? Notes { get; set; }

    /// <summary>Идентификатор упражнения.</summary>
    public int ExerciseId { get; set; }

    /// <summary>Навигационное свойство на упражнение.</summary>
    public Exercise? Exercise { get; set; }
}
