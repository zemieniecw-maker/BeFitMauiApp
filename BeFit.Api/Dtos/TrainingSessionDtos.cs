using System.ComponentModel.DataAnnotations;

namespace BeFit.Api.Dtos;

public record TrainingSessionReadDto(int Id, DateTime StartTime, DateTime EndTime, string? Note);

public class TrainingSessionCreateUpdateDto : IValidatableObject
{
    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    [StringLength(120)]
    public string? Note { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
            yield return new ValidationResult("Czas zakończenia musi być późniejszy niż rozpoczęcie.",
                new[] { nameof(EndTime), nameof(StartTime) });
    }
}

