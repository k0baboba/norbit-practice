using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WorkoutTracker.Api.Data;

// нужен для команды dotnet ef, чтобы создавать миграции без запуска приложения
public class WorkoutDbContextFactory : IDesignTimeDbContextFactory<WorkoutDbContext>
{
    public WorkoutDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<WorkoutDbContext>()
            .UseSqlite("Data Source=workout.db")
            .Options;

        return new WorkoutDbContext(options);
    }
}
