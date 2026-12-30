using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.DTOs;

public class WorkItemResponseDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public WorkItemType Type { get; set; }
    public WorkItemStatus Status { get; set; }
    public WorkItemPriority Priority { get; set; }

    public Guid ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;

    public Guid? UserStoryId { get; set; }
    public Guid? AssignedToId { get; set; }

    public DateTime CreatedAt { get; set; }
}
