using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Data;
using WorkoutTracker.Api.Dtos;
using WorkoutTracker.Api.Models;

namespace WorkoutTracker.Api.Controllers;

/// <summary>
/// Управление тренировочными программами (просмотр, добавление, изменение, удаление).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProgramsController : ControllerBase
{
    private readonly WorkoutDbContext _db;

    /// <summary>
    /// Создаёт контроллер.
    /// </summary>
    /// <param name="db">Контекст базы данных.</param>
    public ProgramsController(WorkoutDbContext db)
    {
        _db = db;
    }

    /// <summary>Получить список всех программ.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainingProgramDto>>> GetAll()
    {
        var result = await _db.Programs
            .AsNoTracking()
            .Select(p => new TrainingProgramDto
            {
                Id = p.Id,
                Name = p.Name,
                Type = p.Type,
                IsActive = p.IsActive
            })
            .ToListAsync();

        return Ok(result);
    }

    /// <summary>Получить программу по идентификатору.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TrainingProgramDto>> GetById(int id)
    {
        var program = await _db.Programs.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (program is null)
        {
            return NotFound();
        }

        return Ok(new TrainingProgramDto
        {
            Id = program.Id,
            Name = program.Name,
            Type = program.Type,
            IsActive = program.IsActive
        });
    }

    /// <summary>Добавить новую программу.</summary>
    [HttpPost]
    public async Task<ActionResult<TrainingProgramDto>> Create(SaveTrainingProgramRequest request)
    {
        var program = new TrainingProgram
        {
            Name = request.Name,
            Type = request.Type,
            IsActive = request.IsActive
        };

        _db.Programs.Add(program);
        await _db.SaveChangesAsync();

        var dto = new TrainingProgramDto
        {
            Id = program.Id,
            Name = program.Name,
            Type = program.Type,
            IsActive = program.IsActive
        };

        return CreatedAtAction(nameof(GetById), new { id = program.Id }, dto);
    }

    /// <summary>Изменить существующую программу.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveTrainingProgramRequest request)
    {
        var program = await _db.Programs.FirstOrDefaultAsync(p => p.Id == id);
        if (program is null)
        {
            return NotFound();
        }

        program.Name = request.Name;
        program.Type = request.Type;
        program.IsActive = request.IsActive;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Удалить программу.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var program = await _db.Programs.FirstOrDefaultAsync(p => p.Id == id);
        if (program is null)
        {
            return NotFound();
        }

        // Нельзя удалить программу, если по её упражнениям есть активности.
        var hasActivities = await _db.Activities.AnyAsync(a => a.Exercise!.ProgramId == id);
        if (hasActivities)
        {
            return BadRequest("Нельзя удалить программу: по её упражнениям есть активности. " +
                              "Сначала удалите активности или сделайте программу неактивной.");
        }

        _db.Programs.Remove(program);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
