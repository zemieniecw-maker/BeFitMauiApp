using System.ComponentModel.DataAnnotations;

namespace BeFit.Api.Models;

public class PerformedExercise : IValidatableObject
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sesja treningowa jest wymagana.")]
    public int TrainingSessionId { get; set; }

    [Required(ErrorMessage = "Typ ćwiczenia jest wymagany.")]
    public int ExerciseTypeId { get; set; }

    [Range(0, 500, ErrorMessage = "Obciążenie musi być w zakresie 0–500.")]
    public decimal LoadKg { get; set; }

    [Range(1, 50, ErrorMessage = "Liczba serii musi być w zakresie 1–50.")]
    public int Sets { get; set; }

    [Range(1, 200, ErrorMessage = "Liczba powtórzeń w serii musi być w zakresie 1–200.")]
    public int RepsPerSet { get; set; }

    public TrainingSession? TrainingSession { get; set; }
    public ExerciseType? ExerciseType { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Przykład dodatkowej walidacji logicznej:
        if (LoadKg == 0 && Sets > 10)
            yield return new ValidationResult("Dla obciążenia 0 kg liczba serii nie powinna przekraczać 10.",
                new[] { nameof(LoadKg), nameof(Sets) });
    }
}
