using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.Interfaces;

public interface IFeatureRepository
{
    Task<bool> EpicExistsAsync(Guid epicId);

    Task<Guid?> GetEpicProjectIdAsync(Guid epicId);

    Task<ProjectRole?> GetProjectRoleAsync(Guid projectId, Guid userId);

    Task<Feature?> GetByIdAsync(Guid featureId);

    Task<List<Feature>> GetAllByEpicIdAsync(Guid epicId);

    Task AddAsync(Feature feature);

    Task DeleteAsync(Feature feature);

    Task SaveChangesAsync();
}