using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.DTOs;

public class UpdateUserStoryStatusDto
{
    public StoryStatus Status { get; set; }
}