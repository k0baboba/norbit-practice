using WorkoutTracker.Api.Models;

namespace WorkoutTracker.Api.Data;

/// <summary>
/// Заполняет базу демонстрационными данными при первом запуске приложения.
/// </summary>
public static class DbSeeder
{
    /// <summary>
    /// Добавляет начальные программы и упражнения, если база пуста.
    /// </summary>
    /// <param name="db">Контекст базы данных.</param>
    public static void Seed(WorkoutDbContext db)
    {
        if (db.Programs.Any())
        {
            return;
        }

        var strength = new TrainingProgram
        {
            Name = "Силовая тренировка",
            Type = "Силовая",
            IsActive = true
        };
        strength.Exercises.Add(new Exercise { Name = "Приседания со штангой", IsActive = true });
        strength.Exercises.Add(new Exercise { Name = "Жим лёжа", IsActive = true });

        var running = new TrainingProgram
        {
            Name = "Бег",
            Type = "Кардио",
            IsActive = true
        };
        running.Exercises.Add(new Exercise { Name = "Пробежка в парке", IsActive = true });

        db.Programs.AddRange(strength, running);
        db.SaveChanges();
    }
}
