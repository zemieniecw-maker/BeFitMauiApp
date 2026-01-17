using BeFit.Api.Data;
using BeFit.Api.Stats;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeFit.Api.Controllers;

[ApiController]
[Route("api/stats")]
[Authorize]
public class StatsController : ControllerBase
{
    private readonly AppDbContext _db;
    public StatsController(AppDbContext db) => _db = db;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("last-4-weeks")]
    public async Task<ActionResult<List<ExerciseStatsDto>>> Last4Weeks()
    {
        var from = DateTime.UtcNow.AddDays(-28);

        // Sesje z ostatnich 4 tygodni (liczone po StartTime)
        var q = _db.PerformedExercises
            .Where(p => p.UserId == UserId)
            .Join(_db.TrainingSessions.Where(s => s.UserId == UserId && s.StartTime.ToUniversalTime() >= from),
                p => p.TrainingSessionId,
                s => s.Id,
                (p, s) => p)
            .Include(p => p.ExerciseType);

        var stats = await q
            .GroupBy(p => new { p.ExerciseTypeId, p.ExerciseType!.Name })
           .Select(g => new ExerciseStatsDto(
    g.Key.ExerciseTypeId,
    g.Key.Name,
    g.Count(),
    g.Sum(x => x.Sets * x.RepsPerSet),
    g.Average(x => x.LoadKg),
    g.Max(x => x.LoadKg)
))
            .OrderByDescending(x => x.TotalReps)
            .ToListAsync();

        return Ok(stats);
    }
}
