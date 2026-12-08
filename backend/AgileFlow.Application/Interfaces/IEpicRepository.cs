
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.Interfaces;

public interface IEpicRepository
{
    Task<bool> ProjectExistsAsync(Guid projectId);

    Task<bool> IsProjectMemberAsync(Guid projectId, Guid userId);

    Task<ProjectRole?> GetProjectRoleAsync(Guid projectId, Guid userId);

    Task<Epic?> GetByIdAsync(Guid epicId);

    Task<List<Epic>> GetAllByProjectIdAsync(Guid projectId);

    Task AddAsync(Epic epic);

    Task DeleteAsync(Epic epic);

    Task SaveChangesAsync();
}
