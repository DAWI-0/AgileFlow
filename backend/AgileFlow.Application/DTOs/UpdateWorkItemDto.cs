
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.DTOs;

public class UpdateWorkItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public WorkItemType Type { get; set; }
    public WorkItemPriority Priority { get; set; }

    public Guid? UserStoryId { get; set; }
    public Guid? AssignedToId { get; set; }
}
