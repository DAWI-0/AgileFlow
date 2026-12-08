using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.DTOs;

public class UpdateUserStoryDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AcceptanceCriteria { get; set; } = string.Empty;

    public int StoryPoints { get; set; }

    public StoryPriority Priority { get; set; }

    public int Position { get; set; }

    public Guid? FeatureId { get; set; }
    public Guid? SprintId { get; set; }
}