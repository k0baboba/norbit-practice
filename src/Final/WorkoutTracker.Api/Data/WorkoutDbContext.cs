using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Models;

namespace WorkoutTracker.Api.Data;

public class WorkoutDbContext : DbContext
{
    public WorkoutDbContext(DbContextOptions<WorkoutDbContext> options)
        : base(options)
    {
    }

    public DbSet<TrainingProgram> Programs => Set<TrainingProgram>();

    public DbSet<Exercise> Exercises => Set<Exercise>();

    public DbSet<Activity> Activities => Set<Activity>();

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

            // Restrict, чтобы нельзя было удалить упражнение, по которому есть активности
            entity.HasOne(a => a.Exercise)
                  .WithMany(e => e.Activities)
                  .HasForeignKey(a => a.ExerciseId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
