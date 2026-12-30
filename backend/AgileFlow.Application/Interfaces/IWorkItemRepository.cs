
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.Interfaces;

public interface IWorkItemRepository
{
    Task<bool> ProjectExistsAsync(Guid projectId);

    Task<ProjectRole?> GetProjectRoleAsync(Guid projectId, Guid userId);

    Task<WorkItem?> GetByIdAsync(Guid workItemId);

    Task<List<WorkItem>> GetAllByProjectIdAsync(Guid projectId);

    Task<List<WorkItem>> GetMyWorkItemsAsync(Guid userId);

    Task<bool> UserStoryBelongsToProjectAsync(Guid userStoryId, Guid projectId);

    Task<bool> UserIsProjectMemberAsync(Guid projectId, Guid userId);

    Task AddAsync(WorkItem workItem);

    Task DeleteAsync(WorkItem workItem);

    Task SaveChangesAsync();
}
