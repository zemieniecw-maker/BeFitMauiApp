using BeFit.Api.Data;
using BeFit.Api.Dtos;
using BeFit.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeFit.Api.Controllers;

[ApiController]
[Route("api/performed-exercises")]
[Authorize]
public class PerformedExercisesController : ControllerBase
{
    private readonly AppDbContext _db;
    public PerformedExercisesController(AppDbContext db) => _db = db;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<List<PerformedExerciseReadDto>>> GetMine()
    {
        var list = await _db.PerformedExercises
            .Where(p => p.UserId == UserId)
            .Include(p => p.ExerciseType)
            .OrderByDescending(p => p.Id)
            .Select(p => new PerformedExerciseReadDto(
                p.Id, p.TrainingSessionId, p.ExerciseTypeId, p.ExerciseType!.Name,
                p.LoadKg, p.Sets, p.RepsPerSet))
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PerformedExerciseReadDto>> GetMine(int id)
    {
        var p = await _db.PerformedExercises
            .Include(x => x.ExerciseType)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);

        if (p is null) return NotFound();

        return Ok(new PerformedExerciseReadDto(p.Id, p.TrainingSessionId, p.ExerciseTypeId, p.ExerciseType!.Name,
            p.LoadKg, p.Sets, p.RepsPerSet));
    }

    [HttpPost]
    public async Task<ActionResult<PerformedExerciseReadDto>> Create(PerformedExerciseCreateUpdateDto dto)
    {
        // Sesja musi należeć do użytkownika
        var sessionOk = await _db.TrainingSessions.AnyAsync(s => s.Id == dto.TrainingSessionId && s.UserId == UserId);
        if (!sessionOk) return BadRequest("Nieprawidłowa sesja (brak dostępu).");

        // Typ ćwiczenia może być publiczny (niepowiązany z user)
        var typeExists = await _db.ExerciseTypes.AnyAsync(t => t.Id == dto.ExerciseTypeId);
        if (!typeExists) return BadRequest("Nieprawidłowy typ ćwiczenia.");

        var entity = new PerformedExercise
        {
            UserId = UserId,
            TrainingSessionId = dto.TrainingSessionId,
            ExerciseTypeId = dto.ExerciseTypeId,
            LoadKg = dto.LoadKg,
            Sets = dto.Sets,
            RepsPerSet = dto.RepsPerSet
        };

        _db.PerformedExercises.Add(entity);
        await _db.SaveChangesAsync();

        var typeName = await _db.ExerciseTypes.Where(x => x.Id == entity.ExerciseTypeId).Select(x => x.Name).SingleAsync();

        return CreatedAtAction(nameof(GetMine), new { id = entity.Id },
            new PerformedExerciseReadDto(entity.Id, entity.TrainingSessionId, entity.ExerciseTypeId, typeName,
                entity.LoadKg, entity.Sets, entity.RepsPerSet));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PerformedExerciseCreateUpdateDto dto)
    {
        var entity = await _db.PerformedExercises.FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);
        if (entity is null) return NotFound();

        var sessionOk = await _db.TrainingSessions.AnyAsync(s => s.Id == dto.TrainingSessionId && s.UserId == UserId);
        if (!sessionOk) return BadRequest("Nieprawidłowa sesja (brak dostępu).");

        var typeExists = await _db.ExerciseTypes.AnyAsync(t => t.Id == dto.ExerciseTypeId);
        if (!typeExists) return BadRequest("Nieprawidłowy typ ćwiczenia.");

        entity.TrainingSessionId = dto.TrainingSessionId;
        entity.ExerciseTypeId = dto.ExerciseTypeId;
        entity.LoadKg = dto.LoadKg;
        entity.Sets = dto.Sets;
        entity.RepsPerSet = dto.RepsPerSet;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.PerformedExercises.FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);
        if (entity is null) return NotFound();

        _db.PerformedExercises.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
