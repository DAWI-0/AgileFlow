
using AgileFlow.Domain.Enums;

namespace AgileFlow.Domain.Entities;

public class UserStory
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AcceptanceCriteria { get; set; } = string.Empty;

    public int StoryPoints { get; set; }

    public StoryStatus Status { get; set; } = StoryStatus.Backlog;
    public StoryPriority Priority { get; set; } = StoryPriority.Medium;

    public int Position { get; set; }

    public Guid? FeatureId { get; set; }
    public Feature? Feature { get; set; }

    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public Guid? SprintId { get; set; }
    public Sprint? Sprint { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<WorkItem> WorkItems { get; set; } = new List<WorkItem>();
}
