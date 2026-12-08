using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.DTOs;

public class AddProjectMemberDto
{
    public Guid UserId { get; set; }

    public ProjectRole Role { get; set; } = ProjectRole.Developer;
}