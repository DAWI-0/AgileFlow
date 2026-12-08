using AgileFlow.Domain.Entities;

namespace AgileFlow.Application.Interfaces;

public interface IProjectMemberRepository
{
    Task<Guid?> GetProjectCreatorIdAsync(Guid projectId);
    
    Task<bool> ProjectExistsAsync(Guid projectId);

    Task<bool> UserExistsAsync(Guid userId);

    Task<ProjectMember?> GetMemberAsync(Guid projectId, Guid userId);

    Task<ProjectMember?> GetMemberByIdAsync(Guid projectId, Guid memberId);

    Task<List<ProjectMember>> GetMembersAsync(Guid projectId);

    Task AddAsync(ProjectMember member);

    Task RemoveAsync(ProjectMember member);

    Task SaveChangesAsync();
}