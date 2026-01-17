using System.ComponentModel.DataAnnotations;

namespace BeFit.Api.Dtos;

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
    [Required]
    public int TrainingSessionId { get; set; }

    [Required]
    public int ExerciseTypeId { get; set; }

    [Range(0, 500)]
    public decimal LoadKg { get; set; }

    [Range(1, 50)]
    public int Sets { get; set; }

    [Range(1, 200)]
    public int RepsPerSet { get; set; }
}

