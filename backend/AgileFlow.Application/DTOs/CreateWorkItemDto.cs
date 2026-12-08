
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.DTOs;

public class CreateWorkItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public WorkItemType Type { get; set; }
    public WorkItemPriority Priority { get; set; } = WorkItemPriority.Medium;

    public Guid? UserStoryId { get; set; }
    public Guid? AssignedToId { get; set; }
}
