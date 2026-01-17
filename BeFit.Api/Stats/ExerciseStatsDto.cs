namespace BeFit.Api.Stats;

public record ExerciseStatsDto(
    int ExerciseTypeId,
    string ExerciseName,
    int TimesPerformed,
    int TotalReps,
    decimal AvgLoadKg,
    decimal MaxLoadKg);