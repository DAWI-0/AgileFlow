
using AgileFlow.Domain.Enums;

namespace AgileFlow.Domain.Entities;

public class WorkItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public WorkItemType Type { get; set; }
    public WorkItemStatus Status { get; set; } = WorkItemStatus.ToDo;
    public WorkItemPriority Priority { get; set; } = WorkItemPriority.Medium;

    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public Guid? UserStoryId { get; set; }
    public UserStory? UserStory { get; set; }

    public Guid? AssignedToId { get; set; }
    public User? AssignedTo { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
