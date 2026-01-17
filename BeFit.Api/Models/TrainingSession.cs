using System.ComponentModel.DataAnnotations;

namespace BeFit.Api.Models;

public class TrainingSession : IValidatableObject
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Czas rozpoczęcia jest wymagany.")]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "Czas zakończenia jest wymagany.")]
    public DateTime EndTime { get; set; }

    [StringLength(120, ErrorMessage = "Notatka może mieć maksymalnie 120 znaków.")]
    public string? Note { get; set; }

    public List<PerformedExercise> PerformedExercises { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
            yield return new ValidationResult("Czas zakończenia musi być późniejszy niż rozpoczęcie.",
                new[] { nameof(EndTime), nameof(StartTime) });

        if (StartTime.Year < 2000 || StartTime.Year > 2100)
            yield return new ValidationResult("Niepoprawny rok rozpoczęcia (2000–2100).", new[] { nameof(StartTime) });

        if (EndTime.Year < 2000 || EndTime.Year > 2100)
            yield return new ValidationResult("Niepoprawny rok zakończenia (2000–2100).", new[] { nameof(EndTime) });
    }
}
