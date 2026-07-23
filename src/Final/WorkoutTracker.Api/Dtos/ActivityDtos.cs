using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Api.Dtos;

/// <summary>Данные активности, возвращаемые клиенту.</summary>
public class ActivityDto
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public int Minutes { get; set; }
    public string? Notes { get; set; }
    public int ExerciseId { get; set; }
    public string? ExerciseName { get; set; }
}

/// <summary>Данные для создания активности.</summary>
public class CreateActivityRequest
{
    /// <summary>Дата активности (без учёта времени).</summary>
    [Required]
    public DateOnly Date { get; set; }

    /// <summary>Количество минут (от 1 до 1440).</summary>
    [Range(1, 1440, ErrorMessage = "Количество минут должно быть от 1 до 1440")]
    public int Minutes { get; set; }

    /// <summary>Примечание.</summary>
    [MaxLength(500)]
    public string? Notes { get; set; }

    /// <summary>Идентификатор упражнения (должно быть активным).</summary>
    [Required(ErrorMessage = "Упражнение обязательно")]
    public int ExerciseId { get; set; }
}

/// <summary>Данные для изменения активности.</summary>
public class UpdateActivityRequest
{
    /// <summary>Дата активности (без учёта времени).</summary>
    [Required]
    public DateOnly Date { get; set; }

    /// <summary>Количество минут (от 1 до 1440).</summary>
    [Range(1, 1440, ErrorMessage = "Количество минут должно быть от 1 до 1440")]
    public int Minutes { get; set; }

    /// <summary>Примечание.</summary>
    [MaxLength(500)]
    public string? Notes { get; set; }

    /// <summary>Идентификатор упражнения.</summary>
    [Required(ErrorMessage = "Упражнение обязательно")]
    public int ExerciseId { get; set; }
}

/// <summary>Сводка активности за день с цветом стикера.</summary>
public class DaySummaryDto
{
    public DateOnly Date { get; set; }

    /// <summary>Суммарное количество минут за день.</summary>
    public int TotalMinutes { get; set; }

    /// <summary>Цвет стикера: yellow (менее 30), green (30–90), red (более 90).</summary>
    public string StickerColor { get; set; } = string.Empty;

    /// <summary>Текстовое пояснение к стикеру.</summary>
    public string Description { get; set; } = string.Empty;
}
