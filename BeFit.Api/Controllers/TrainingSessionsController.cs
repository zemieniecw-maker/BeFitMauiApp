using BeFit.Api.Data;
using BeFit.Api.Dtos;
using BeFit.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeFit.Api.Controllers;

[ApiController]
[Route("api/training-sessions")]
[Authorize]
public class TrainingSessionsController : ControllerBase
{
    private readonly AppDbContext _db;
    public TrainingSessionsController(AppDbContext db) => _db = db;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<List<TrainingSessionReadDto>>> GetMine()
    {
        var list = await _db.TrainingSessions
            .Where(s => s.UserId == UserId)
            .OrderByDescending(s => s.StartTime)
            .Select(s => new TrainingSessionReadDto(s.Id, s.StartTime, s.EndTime, s.Note))
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TrainingSessionReadDto>> GetMine(int id)
    {
        var s = await _db.TrainingSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);
        if (s is null) return NotFound();
        return Ok(new TrainingSessionReadDto(s.Id, s.StartTime, s.EndTime, s.Note));
    }

    [HttpPost]
    public async Task<ActionResult<TrainingSessionReadDto>> Create(TrainingSessionCreateUpdateDto dto)
    {
        var entity = new TrainingSession
        {
            UserId = UserId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Note = dto.Note?.Trim()
        };

        _db.TrainingSessions.Add(entity);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMine), new { id = entity.Id },
            new TrainingSessionReadDto(entity.Id, entity.StartTime, entity.EndTime, entity.Note));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TrainingSessionCreateUpdateDto dto)
    {
        var entity = await _db.TrainingSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);
        if (entity is null) return NotFound();

        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.Note = dto.Note?.Trim();
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.TrainingSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);
        if (entity is null) return NotFound();

        _db.TrainingSessions.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

