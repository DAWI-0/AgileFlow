
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _repository;

    public ProjectService(IProjectRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProjectResponseDto> CreateProjectAsync(
        CreateProjectDto dto,
        Guid creatorId)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Project name is required.");

        if (dto.Name.Length > 200)
            throw new ArgumentException("Project name cannot exceed 200 characters.");

        if (!await _repository.UserExistsAsync(creatorId))
            throw new KeyNotFoundException("Creator not found.");

        var project = new Project
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim() ?? string.Empty,
            CreatedById = creatorId,
            CreatedAt = DateTime.UtcNow
        };

        var member = new ProjectMember
        {
            ProjectId = project.Id,
            UserId = creatorId,
            Role = ProjectRole.ProductOwner,
            JoinedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(project, member);
        await _repository.SaveChangesAsync();

        return MapToDto(project);
    }

    public async Task<ProjectResponseDto?> GetProjectByIdAsync(
        Guid projectId,
        Guid userId)
    {
        var project = await _repository.GetByIdForUserAsync(
            projectId,
            userId);

        return project == null ? null : MapToDto(project);
    }

    public async Task<List<ProjectResponseDto>> GetAllProjectsAsync(Guid userId)
    {
        var projects = await _repository.GetAllByUserIdAsync(userId);

        return projects.Select(MapToDto).ToList();
    }

    public async Task<bool> UpdateProjectAsync(
        Guid projectId,
        CreateProjectDto dto,
        Guid userId)
    {
        var project = await _repository.GetByIdAsync(projectId);

        if (project == null || project.CreatedById != userId)
            return false;

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Project name is required.");

        if (dto.Name.Length > 200)
            throw new ArgumentException("Project name cannot exceed 200 characters.");

        project.Name = dto.Name.Trim();
        project.Description = dto.Description?.Trim() ?? string.Empty;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteProjectAsync(Guid projectId, Guid userId)
    {
        var project = await _repository.GetByIdAsync(projectId);

        if (project == null || project.CreatedById != userId)
            return false;

        await _repository.DeleteAsync(project);

        return true;
    }

    private static ProjectResponseDto MapToDto(Project project)
    {
        return new ProjectResponseDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedById = project.CreatedById,
            CreatedAt = project.CreatedAt
        };
    }
}
