using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WorkoutTracker.Api.Data;

/// <summary>
/// Фабрика контекста для инструментов EF Core.
/// Позволяет команде «dotnet ef» создавать миграции, не запуская приложение целиком.
/// </summary>
public class WorkoutDbContextFactory : IDesignTimeDbContextFactory<WorkoutDbContext>
{
    /// <summary>
    /// Создаёт контекст базы данных для использования на этапе разработки.
    /// </summary>
    /// <param name="args">Аргументы командной строки.</param>
    /// <returns>Контекст базы данных.</returns>
    public WorkoutDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<WorkoutDbContext>()
            .UseSqlite("Data Source=workout.db")
            .Options;

        return new WorkoutDbContext(options);
    }
}
