using System.ComponentModel.DataAnnotations;

namespace BeFit.Api.Models;

public class ExerciseType
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Zbyt krótka nazwa")]
    public string Name { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Zbyt długa nazwa")]
    public string? Description { get; set; }
}

