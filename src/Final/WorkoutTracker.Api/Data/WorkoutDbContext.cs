using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Models;

namespace WorkoutTracker.Api.Data;

/// <summary>
/// Контекст базы данных приложения. Через него Entity Framework Core работает с таблицами.
/// </summary>
public class WorkoutDbContext : DbContext
{
    /// <summary>
    /// Создаёт контекст базы данных.
    /// </summary>
    /// <param name="options">Параметры контекста, включая строку подключения.</param>
    public WorkoutDbContext(DbContextOptions<WorkoutDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Тренировочные программы.
    /// </summary>
    public DbSet<TrainingProgram> Programs => Set<TrainingProgram>();

    /// <summary>
    /// Упражнения.
    /// </summary>
    public DbSet<Exercise> Exercises => Set<Exercise>();

    /// <summary>
    /// Активности, то есть факты выполненных тренировок.
    /// </summary>
    public DbSet<Activity> Activities => Set<Activity>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TrainingProgram>(entity =>
        {
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Type).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Exercise>(entity =>
        {
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);

            entity.HasOne(e => e.Program)
                  .WithMany(p => p.Exercises)
                  .HasForeignKey(e => e.ProgramId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Activity>(entity =>
        {
            entity.Property(a => a.Notes).HasMaxLength(500);

            // Поведение Restrict не даёт удалить упражнение, по которому есть активности.
            entity.HasOne(a => a.Exercise)
                  .WithMany(e => e.Activities)
                  .HasForeignKey(a => a.ExerciseId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
