using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Controllers;
using WorkoutTracker.Api.Data;
using WorkoutTracker.Api.Dtos;
using WorkoutTracker.Api.Models;

namespace WorkoutTracker.Tests;

public class ActivitiesControllerTests
{
    // На каждый тест создаётся своя база в памяти, чтобы тесты не влияли друг на друга.
    private static WorkoutDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<WorkoutDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new WorkoutDbContext(options);
    }

    private static (int activeExerciseId, int inactiveExerciseId) SeedExercises(WorkoutDbContext db)
    {
        var program = new TrainingProgram { Name = "Тест", Type = "Силовая", IsActive = true };
        var active = new Exercise { Name = "Активное", IsActive = true, Program = program };
        var inactive = new Exercise { Name = "Неактивное", IsActive = false, Program = program };

        db.Exercises.AddRange(active, inactive);
        db.SaveChanges();

        return (active.Id, inactive.Id);
    }

    [Fact]
    public async Task Create_Rejects_Inactive_Exercise()
    {
        using var db = CreateContext();
        var (_, inactiveId) = SeedExercises(db);
        var controller = new ActivitiesController(db);

        var result = await controller.Create(new CreateActivityRequest
        {
            Date = new DateOnly(2026, 7, 21),
            Minutes = 30,
            ExerciseId = inactiveId
        });

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Create_Succeeds_For_Active_Exercise()
    {
        using var db = CreateContext();
        var (activeId, _) = SeedExercises(db);
        var controller = new ActivitiesController(db);

        var result = await controller.Create(new CreateActivityRequest
        {
            Date = new DateOnly(2026, 7, 21),
            Minutes = 45,
            ExerciseId = activeId
        });

        Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(1, await db.Activities.CountAsync());
    }

    [Fact]
    public async Task Create_Rejects_When_Daily_Limit_Exceeded()
    {
        using var db = CreateContext();
        var (activeId, _) = SeedExercises(db);
        var date = new DateOnly(2026, 7, 21);

        db.Activities.Add(new Activity { Date = date, Minutes = 1400, ExerciseId = activeId });
        db.SaveChanges();

        var controller = new ActivitiesController(db);

        // Сумма 1400 + 100 превышает суточный лимит 1440 минут.
        var result = await controller.Create(new CreateActivityRequest
        {
            Date = date,
            Minutes = 100,
            ExerciseId = activeId
        });

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Theory]
    [InlineData(20, "yellow")]
    [InlineData(30, "green")]
    [InlineData(90, "green")]
    [InlineData(120, "red")]
    public async Task DaySummary_Returns_Correct_Sticker_Color(int minutes, string expectedColor)
    {
        using var db = CreateContext();
        var (activeId, _) = SeedExercises(db);
        var date = new DateOnly(2026, 7, 21);

        db.Activities.Add(new Activity { Date = date, Minutes = minutes, ExerciseId = activeId });
        db.SaveChanges();

        var controller = new ActivitiesController(db);
        var result = await controller.GetDaySummary(date);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var summary = Assert.IsType<DaySummaryDto>(ok.Value);

        Assert.Equal(expectedColor, summary.StickerColor);
        Assert.Equal(minutes, summary.TotalMinutes);
    }

    [Fact]
    public async Task Update_Forbids_Changing_Exercise_When_Current_Is_Inactive()
    {
        using var db = CreateContext();
        var (activeId, inactiveId) = SeedExercises(db);
        var date = new DateOnly(2026, 7, 21);

        var activity = new Activity { Date = date, Minutes = 30, ExerciseId = inactiveId };
        db.Activities.Add(activity);
        db.SaveChanges();

        var controller = new ActivitiesController(db);

        var result = await controller.Update(activity.Id, new UpdateActivityRequest
        {
            Date = date,
            Minutes = 30,
            ExerciseId = activeId
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
