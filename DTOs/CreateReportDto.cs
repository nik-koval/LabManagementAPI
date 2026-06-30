namespace APIproject.DTOs;

public class CreateReportDto
{
    public int LabWorkId { get; set; }

    public string Content { get; set; } = string.Empty;
}