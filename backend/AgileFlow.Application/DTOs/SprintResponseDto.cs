using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.DTOs;

public class SprintResponseDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Goal { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public SprintStatus Status { get; set; }

    public Guid ProjectId { get; set; }

    public DateTime CreatedAt { get; set; }
}