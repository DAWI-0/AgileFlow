using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.DTOs;

public class UserStoryResponseDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AcceptanceCriteria { get; set; } = string.Empty;

    public int StoryPoints { get; set; }

    public StoryStatus Status { get; set; }
    public StoryPriority Priority { get; set; }

    public int Position { get; set; }

    public Guid? FeatureId { get; set; }
    public Guid ProjectId { get; set; }
    public Guid? SprintId { get; set; }

    public DateTime CreatedAt { get; set; }
}