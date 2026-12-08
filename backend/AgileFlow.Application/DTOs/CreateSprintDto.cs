namespace AgileFlow.Application.DTOs;

public class CreateSprintDto
{
    public string Name { get; set; } = string.Empty;
    public string Goal { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}