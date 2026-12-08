
using AgileFlow.Application.DTOs;

namespace AgileFlow.Application.Interfaces;

public interface IProjectService
{
    Task<ProjectResponseDto> CreateProjectAsync(
        CreateProjectDto dto,
        Guid creatorId
    );

    Task<ProjectResponseDto?> GetProjectByIdAsync(
        Guid projectId,
        Guid userId
    );

    Task<List<ProjectResponseDto>> GetAllProjectsAsync(Guid userId);

    Task<bool> UpdateProjectAsync(
        Guid projectId,
        CreateProjectDto dto,
        Guid userId
    );

    Task<bool> DeleteProjectAsync(Guid projectId, Guid userId);
}
