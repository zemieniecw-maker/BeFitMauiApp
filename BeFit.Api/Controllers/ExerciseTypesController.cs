using BeFit.Api.Data;
using BeFit.Api.Dtos;
using BeFit.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Api.Controllers;

[ApiController]
[Route("api/exercise-types")]
public class ExerciseTypesController : ControllerBase
{
    private readonly AppDbContext _db;
    public ExerciseTypesController(AppDbContext db) => _db = db;

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<ExerciseTypeReadDto>>> GetAll()
    {
        var items = await _db.ExerciseTypes
            .OrderBy(x => x.Name)
            .Select(x => new ExerciseTypeReadDto(x.Id, x.Name, x.Description))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ExerciseTypeReadDto>> Get(int id)
    {
        var x = await _db.ExerciseTypes.FindAsync(id);
        if (x is null) return NotFound();
        return Ok(new ExerciseTypeReadDto(x.Id, x.Name, x.Description));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ExerciseTypeReadDto>> Create(ExerciseTypeCreateUpdateDto dto)
    {
        var entity = new ExerciseType { Name = dto.Name.Trim(), Description = dto.Description?.Trim() };
        _db.ExerciseTypes.Add(entity);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = entity.Id }, new ExerciseTypeReadDto(entity.Id, entity.Name, entity.Description));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, ExerciseTypeCreateUpdateDto dto)
    {
        var entity = await _db.ExerciseTypes.FindAsync(id);
        if (entity is null) return NotFound();

        entity.Name = dto.Name.Trim();
        entity.Description = dto.Description?.Trim();
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.ExerciseTypes.FindAsync(id);
        if (entity is null) return NotFound();

        _db.ExerciseTypes.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
