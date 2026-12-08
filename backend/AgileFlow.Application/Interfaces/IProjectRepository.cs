
using AgileFlow.Domain.Entities;

namespace AgileFlow.Application.Interfaces;

public interface IProjectRepository
{
    Task<bool> UserExistsAsync(Guid userId);

    Task<Project?> GetByIdAsync(Guid projectId);

    Task<Project?> GetByIdForUserAsync(Guid projectId, Guid userId);

    Task<List<Project>> GetAllByUserIdAsync(Guid userId);

    Task AddAsync(Project project, ProjectMember member);

    Task SaveChangesAsync();

    Task DeleteAsync(Project project);
}
