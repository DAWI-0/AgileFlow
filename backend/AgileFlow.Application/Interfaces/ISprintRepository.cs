using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.Interfaces;

public interface ISprintRepository
{
    Task<bool> ProjectExistsAsync(Guid projectId);

    Task<ProjectRole?> GetProjectRoleAsync(
        Guid projectId,
        Guid userId);

    Task<Sprint?> GetByIdAsync(Guid sprintId);

    Task<List<Sprint>> GetAllByProjectIdAsync(Guid projectId);

    Task<bool> HasActiveSprintAsync(Guid projectId);

    Task<bool> HasActiveSprintAsync(Guid projectId, Guid excludedSprintId);

    Task AddAsync(Sprint sprint);

    Task DeleteAsync(Sprint sprint);

    Task SaveChangesAsync();
}