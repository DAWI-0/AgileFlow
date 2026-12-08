namespace AgileFlow.Application.DTOs;

public class MessageResponseDto
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;

    public Guid ProjectId { get; set; }
    public Guid SenderId { get; set; }

    public DateTime SentAt { get; set; }
}