
using AgileFlow.Domain.Enums;

namespace AgileFlow.Domain.Entities;

public class ProjectMember
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public ProjectRole Role { get; set; } = ProjectRole.Developer;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
