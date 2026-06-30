using System.ComponentModel.DataAnnotations;

namespace APIproject.DTOs;

public class PatchLabWorkDto
{
    [StringLength(100, MinimumLength = 3)]
    public string? Title { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }
}