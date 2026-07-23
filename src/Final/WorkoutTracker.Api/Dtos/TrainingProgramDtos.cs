using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Api.Dtos;

/// <summary>Данные программы, возвращаемые клиенту.</summary>
public class TrainingProgramDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

/// <summary>Данные для создания или изменения программы.</summary>
public class SaveTrainingProgramRequest
{
    /// <summary>Название программы.</summary>
    [Required(ErrorMessage = "Название обязательно")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Тип программы («Силовая», «Кардио», «Растяжка» и т.п.).</summary>
    [Required(ErrorMessage = "Тип обязателен")]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty;

    /// <summary>Активна ли программа в текущий момент.</summary>
    public bool IsActive { get; set; } = true;
}
