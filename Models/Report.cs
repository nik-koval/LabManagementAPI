namespace APIproject.Models;

public class Report
{
    public int Id { get; set; }

    public int LabWorkId { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}