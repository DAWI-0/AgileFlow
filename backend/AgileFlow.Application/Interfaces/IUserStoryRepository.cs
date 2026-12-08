using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.Interfaces;

public interface IUserStoryRepository
{
    Task<bool> ProjectExistsAsync(Guid projectId);

    Task<ProjectRole?> GetProjectRoleAsync(
        Guid projectId,
        Guid userId);

    Task<Guid?> GetFeatureProjectIdAsync(Guid featureId);

    Task<Guid?> GetSprintProjectIdAsync(Guid sprintId);

    Task<UserStory?> GetByIdAsync(Guid userStoryId);

    Task<List<UserStory>> GetAllByProjectIdAsync(Guid projectId);

    Task AddAsync(UserStory userStory);

    Task DeleteAsync(UserStory userStory);

    Task SaveChangesAsync();
}