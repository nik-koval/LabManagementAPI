namespace APIproject.DTOs;
using System.ComponentModel.DataAnnotations;    

public class CreateLabWorkDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}