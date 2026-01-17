using System.ComponentModel.DataAnnotations;

namespace BeFit.Api.Dtos;

public record ExerciseTypeReadDto(int Id, string Name, string? Description);

public class ExerciseTypeCreateUpdateDto
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }
}