namespace AgileFlow.Application.DTOs;

public class FeatureResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid EpicId { get; set; }
    public DateTime CreatedAt { get; set; }
}