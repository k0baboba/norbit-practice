using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Data;
using WorkoutTracker.Api.Dtos;
using WorkoutTracker.Api.Models;

namespace WorkoutTracker.Api.Controllers;

/// <summary>
/// Управление активностями (фактами выполненных тренировок) со всеми бизнес-правилами.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ActivitiesController : ControllerBase
{
    // Максимально допустимая суммарная длительность активностей за день (24 часа).
    private const int MaxMinutesPerDay = 1440;

    private readonly WorkoutDbContext _db;

    /// <summary>
    /// Создаёт контроллер.
    /// </summary>
    /// <param name="db">Контекст базы данных.</param>
    public ActivitiesController(WorkoutDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Список активностей.
    /// Без параметров — за всё время.
    /// <c>?date=2026-07-21</c> — за конкретный день.
    /// <c>?year=2026&amp;month=7</c> — за месяц.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActivityDto>>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] int? year,
        [FromQuery] int? month)
    {
        var query = _db.Activities.AsNoTracking().AsQueryable();

        if (date is not null)
        {
            query = query.Where(a => a.Date == date.Value);
        }
        else if (year is not null && month is not null)
        {
            if (month < 1 || month > 12)
            {
                return BadRequest("Месяц должен быть в диапазоне 1..12.");
            }

            // Фильтр по диапазону дат отрабатывает на стороне базы данных.
            var start = new DateOnly(year.Value, month.Value, 1);
            var end = start.AddMonths(1);
            query = query.Where(a => a.Date >= start && a.Date < end);
        }

        var result = await query
            .OrderByDescending(a => a.Date)
            .Select(a => new ActivityDto
            {
                Id = a.Id,
                Date = a.Date,
                Minutes = a.Minutes,
                Notes = a.Notes,
                ExerciseId = a.ExerciseId,
                ExerciseName = a.Exercise!.Name
            })
            .ToListAsync();

        return Ok(result);
    }

    /// <summary>Получить активность по идентификатору.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ActivityDto>> GetById(int id)
    {
        var dto = await _db.Activities.AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new ActivityDto
            {
                Id = a.Id,
                Date = a.Date,
                Minutes = a.Minutes,
                Notes = a.Notes,
                ExerciseId = a.ExerciseId,
                ExerciseName = a.Exercise!.Name
            })
            .FirstOrDefaultAsync();

        if (dto is null)
        {
            return NotFound();
        }

        return Ok(dto);
    }

    /// <summary>
    /// Сводка за день: суммарные минуты и цвет стикера.
    /// Менее 30 минут — жёлтый (низкая активность), 30–90 — зелёный (норма),
    /// более 90 — красный (высокая активность, возможно переутомление).
    /// </summary>
    [HttpGet("summary")]
    public async Task<ActionResult<DaySummaryDto>> GetDaySummary([FromQuery] DateOnly date)
    {
        var total = await GetDayTotalMinutesAsync(date);

        var (color, description) = total switch
        {
            < 30 => ("yellow", "Низкая активность"),
            <= 90 => ("green", "Активность в норме"),
            _ => ("red", "Высокая активность, возможно переутомление")
        };

        return Ok(new DaySummaryDto
        {
            Date = date,
            TotalMinutes = total,
            StickerColor = color,
            Description = description
        });
    }

    /// <summary>Добавить новую активность.</summary>
    [HttpPost]
    public async Task<ActionResult<ActivityDto>> Create(CreateActivityRequest request)
    {
        // Неактивное упражнение выбрать нельзя.
        var exercise = await _db.Exercises.FirstOrDefaultAsync(e => e.Id == request.ExerciseId);
        if (exercise is null)
        {
            return BadRequest($"Упражнение с Id={request.ExerciseId} не найдено.");
        }
        if (!exercise.IsActive)
        {
            return BadRequest("Нельзя выбрать неактивное упражнение.");
        }

        // Суммарная длительность за день не должна превышать лимит.
        var dayTotal = await GetDayTotalMinutesAsync(request.Date);
        if (dayTotal + request.Minutes > MaxMinutesPerDay)
        {
            return BadRequest($"Превышен суточный лимит: за {request.Date:yyyy-MM-dd} уже {dayTotal} мин, " +
                              $"добавить {request.Minutes} нельзя (максимум {MaxMinutesPerDay}).");
        }

        var activity = new Activity
        {
            Date = request.Date,
            Minutes = request.Minutes,
            Notes = request.Notes,
            ExerciseId = request.ExerciseId
        };

        _db.Activities.Add(activity);
        await _db.SaveChangesAsync();

        var dto = new ActivityDto
        {
            Id = activity.Id,
            Date = activity.Date,
            Minutes = activity.Minutes,
            Notes = activity.Notes,
            ExerciseId = activity.ExerciseId,
            ExerciseName = exercise.Name
        };

        return CreatedAtAction(nameof(GetById), new { id = activity.Id }, dto);
    }

    /// <summary>Изменить существующую активность.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateActivityRequest request)
    {
        var activity = await _db.Activities
            .Include(a => a.Exercise)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (activity is null)
        {
            return NotFound();
        }

        var isExerciseChanged = request.ExerciseId != activity.ExerciseId;

        // Если упражнение стало неактивным, менять его у этой активности нельзя.
        if (isExerciseChanged && activity.Exercise is not null && !activity.Exercise.IsActive)
        {
            return BadRequest("Упражнение стало неактивным — менять его для этой активности нельзя.");
        }

        // Новое упражнение тоже должно быть активным.
        if (isExerciseChanged)
        {
            var newExercise = await _db.Exercises.FirstOrDefaultAsync(e => e.Id == request.ExerciseId);
            if (newExercise is null)
            {
                return BadRequest($"Упражнение с Id={request.ExerciseId} не найдено.");
            }
            if (!newExercise.IsActive)
            {
                return BadRequest("Нельзя выбрать неактивное упражнение.");
            }
        }

        // Сама запись исключается из суммы, иначе её минуты будут учтены дважды.
        var dayTotal = await GetDayTotalMinutesAsync(request.Date, excludeActivityId: id);
        if (dayTotal + request.Minutes > MaxMinutesPerDay)
        {
            return BadRequest($"Превышен суточный лимит: за {request.Date:yyyy-MM-dd} уже {dayTotal} мин " +
                              $"(без учёта этой записи), добавить {request.Minutes} нельзя (максимум {MaxMinutesPerDay}).");
        }

        activity.Date = request.Date;
        activity.Minutes = request.Minutes;
        activity.Notes = request.Notes;
        activity.ExerciseId = request.ExerciseId;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Удалить активность.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var activity = await _db.Activities.FirstOrDefaultAsync(a => a.Id == id);
        if (activity is null)
        {
            return NotFound();
        }

        _db.Activities.Remove(activity);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Возвращает суммарное количество минут активностей за указанный день.
    /// Параметр excludeActivityId позволяет исключить конкретную запись
    /// (нужно при редактировании, чтобы не считать её дважды).
    /// </summary>
    private async Task<int> GetDayTotalMinutesAsync(DateOnly date, int? excludeActivityId = null)
    {
        var query = _db.Activities.Where(a => a.Date == date);
        if (excludeActivityId is not null)
        {
            query = query.Where(a => a.Id != excludeActivityId.Value);
        }

        // Приведение к int? нужно, чтобы Sum по пустой выборке вернул null вместо исключения.
        return await query.SumAsync(a => (int?)a.Minutes) ?? 0;
    }
}
