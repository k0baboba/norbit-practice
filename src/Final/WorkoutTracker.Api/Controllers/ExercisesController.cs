using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Data;
using WorkoutTracker.Api.Dtos;
using WorkoutTracker.Api.Models;

namespace WorkoutTracker.Api.Controllers;

/// <summary>
/// Управление упражнениями (просмотр, добавление, изменение, удаление).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ExercisesController : ControllerBase
{
    private readonly WorkoutDbContext _db;

    /// <summary>
    /// Создаёт контроллер.
    /// </summary>
    /// <param name="db">Контекст базы данных.</param>
    public ExercisesController(WorkoutDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Получить список упражнений.
    /// Параметр onlyActive=true оставляет только активные упражнения
    /// (например, чтобы предложить их при заведении активности).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExerciseDto>>> GetAll([FromQuery] bool onlyActive = false)
    {
        var query = _db.Exercises.AsNoTracking().AsQueryable();
        if (onlyActive)
        {
            query = query.Where(e => e.IsActive);
        }

        var result = await query
            .Select(e => new ExerciseDto
            {
                Id = e.Id,
                Name = e.Name,
                ProgramId = e.ProgramId,
                ProgramName = e.Program!.Name,
                IsActive = e.IsActive
            })
            .ToListAsync();

        return Ok(result);
    }

    /// <summary>Получить упражнение по идентификатору.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExerciseDto>> GetById(int id)
    {
        var dto = await _db.Exercises.AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new ExerciseDto
            {
                Id = e.Id,
                Name = e.Name,
                ProgramId = e.ProgramId,
                ProgramName = e.Program!.Name,
                IsActive = e.IsActive
            })
            .FirstOrDefaultAsync();

        if (dto is null)
        {
            return NotFound();
        }

        return Ok(dto);
    }

    /// <summary>Добавить новое упражнение.</summary>
    [HttpPost]
    public async Task<ActionResult<ExerciseDto>> Create(SaveExerciseRequest request)
    {
        var program = await _db.Programs.FirstOrDefaultAsync(p => p.Id == request.ProgramId);
        if (program is null)
        {
            return BadRequest($"Программа с Id={request.ProgramId} не найдена.");
        }

        var exercise = new Exercise
        {
            Name = request.Name,
            ProgramId = request.ProgramId,
            IsActive = request.IsActive
        };

        _db.Exercises.Add(exercise);
        await _db.SaveChangesAsync();

        var dto = new ExerciseDto
        {
            Id = exercise.Id,
            Name = exercise.Name,
            ProgramId = exercise.ProgramId,
            ProgramName = program.Name,
            IsActive = exercise.IsActive
        };

        return CreatedAtAction(nameof(GetById), new { id = exercise.Id }, dto);
    }

    /// <summary>Изменить существующее упражнение.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveExerciseRequest request)
    {
        var exercise = await _db.Exercises.FirstOrDefaultAsync(e => e.Id == id);
        if (exercise is null)
        {
            return NotFound();
        }

        var programExists = await _db.Programs.AnyAsync(p => p.Id == request.ProgramId);
        if (!programExists)
        {
            return BadRequest($"Программа с Id={request.ProgramId} не найдена.");
        }

        exercise.Name = request.Name;
        exercise.ProgramId = request.ProgramId;
        exercise.IsActive = request.IsActive;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Удалить упражнение.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var exercise = await _db.Exercises.FirstOrDefaultAsync(e => e.Id == id);
        if (exercise is null)
        {
            return NotFound();
        }

        // Нельзя удалить упражнение, если по нему есть активности.
        var hasActivities = await _db.Activities.AnyAsync(a => a.ExerciseId == id);
        if (hasActivities)
        {
            return BadRequest("Нельзя удалить упражнение: по нему есть активности. " +
                              "Сделайте его неактивным (IsActive = false).");
        }

        _db.Exercises.Remove(exercise);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
