using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeFit.Mobile.Models;

public record ExerciseTypeReadDto(int Id, string Name, string? Description);
public class ExerciseTypeCreateUpdateDto
{
    public string Name { get; set; } = "";
    public string? Description { get; set; }
}

public record TrainingSessionReadDto(int Id, DateTime StartTime, DateTime EndTime, string? Note);
public class TrainingSessionCreateUpdateDto
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? Note { get; set; }
}

public record PerformedExerciseReadDto(
    int Id,
    int TrainingSessionId,
    int ExerciseTypeId,
    string ExerciseTypeName,
    decimal LoadKg,
    int Sets,
    int RepsPerSet);

public class PerformedExerciseCreateUpdateDto
{
    public int TrainingSessionId { get; set; }
    public int ExerciseTypeId { get; set; }
    public decimal LoadKg { get; set; }
    public int Sets { get; set; }
    public int RepsPerSet { get; set; }
}

public record AuthResult(string Token, DateTime ExpiresAtUtc);

public class RegisterDto { public string Email { get; set; } = ""; public string Password { get; set; } = ""; }
public class LoginDto { public string Email { get; set; } = ""; public string Password { get; set; } = ""; }

public record ExerciseStatsDto(
    int ExerciseTypeId,
    string ExerciseName,
    int TimesPerformed,
    int TotalReps,
    decimal AvgLoadKg,
    decimal MaxLoadKg);

