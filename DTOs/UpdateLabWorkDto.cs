using System.ComponentModel.DataAnnotations;

namespace APIproject.DTOs;

public class UpdateLabWorkDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}