using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.Services;

public class SprintService : ISprintService
{
    private readonly ISprintRepository _repository;

    public SprintService(ISprintRepository repository)
    {
        _repository = repository;
    }

    public async Task<SprintResponseDto> CreateSprintAsync(
        Guid projectId,
        CreateSprintDto dto,
        Guid requesterId)
    {
        if (!await _repository.ProjectExistsAsync(projectId))
            throw new KeyNotFoundException("Project not found.");

        await EnsureProductOwnerAsync(projectId, requesterId);
        ValidateSprintData(dto.Name, dto.Goal, dto.StartDate, dto.EndDate);

        var sprint = new Sprint
        {
            Name = dto.Name.Trim(),
            Goal = dto.Goal?.Trim() ?? string.Empty,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = SprintStatus.Planned,
            ProjectId = projectId,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(sprint);
        await _repository.SaveChangesAsync();

        return MapToDto(sprint);
    }

    public async Task<SprintResponseDto?> GetSprintByIdAsync(
        Guid sprintId,
        Guid requesterId)
    {
        var sprint = await _repository.GetByIdAsync(sprintId);

        if (sprint == null)
            return null;

        await EnsureProjectMemberAsync(sprint.ProjectId, requesterId);

        return MapToDto(sprint);
    }

    public async Task<List<SprintResponseDto>> GetSprintsByProjectIdAsync(
        Guid projectId,
        Guid requesterId)
    {
        if (!await _repository.ProjectExistsAsync(projectId))
            throw new KeyNotFoundException("Project not found.");

        await EnsureProjectMemberAsync(projectId, requesterId);

        var sprints = await _repository.GetAllByProjectIdAsync(projectId);

        return sprints.Select(MapToDto).ToList();
    }

    public async Task<bool> UpdateSprintAsync(
        Guid sprintId,
        UpdateSprintDto dto,
        Guid requesterId)
    {
        var sprint = await _repository.GetByIdAsync(sprintId);

        if (sprint == null)
            return false;

        await EnsureManagerRoleAsync(sprint.ProjectId, requesterId);

        if (sprint.Status == SprintStatus.Completed)
            throw new InvalidOperationException(
                "A completed Sprint cannot be modified.");

        ValidateSprintData(dto.Name, dto.Goal, dto.StartDate, dto.EndDate);

        sprint.Name = dto.Name.Trim();
        sprint.Goal = dto.Goal?.Trim() ?? string.Empty;
        sprint.StartDate = dto.StartDate;
        sprint.EndDate = dto.EndDate;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> StartSprintAsync(
        Guid sprintId,
        Guid requesterId)
    {
        var sprint = await _repository.GetByIdAsync(sprintId);

        if (sprint == null)
            return false;

        await EnsureManagerRoleAsync(sprint.ProjectId, requesterId);

        if (sprint.Status != SprintStatus.Planned)
            throw new InvalidOperationException(
                "Only a planned Sprint can be started.");

        if (await _repository.HasActiveSprintAsync(sprint.ProjectId))
            throw new InvalidOperationException(
                "This project already has an active Sprint.");

        sprint.Status = SprintStatus.Active;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> CompleteSprintAsync(
        Guid sprintId,
        Guid requesterId)
    {
        var sprint = await _repository.GetByIdAsync(sprintId);

        if (sprint == null)
            return false;

        await EnsureManagerRoleAsync(sprint.ProjectId, requesterId);

        if (sprint.Status != SprintStatus.Active)
            throw new InvalidOperationException(
                "Only an active Sprint can be completed.");

        sprint.Status = SprintStatus.Completed;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteSprintAsync(
        Guid sprintId,
        Guid requesterId)
    {
        var sprint = await _repository.GetByIdAsync(sprintId);

        if (sprint == null)
            return false;

        await EnsureProductOwnerAsync(sprint.ProjectId, requesterId);

        if (sprint.Status == SprintStatus.Active)
            throw new InvalidOperationException(
                "An active Sprint cannot be deleted.");

        await _repository.DeleteAsync(sprint);
        await _repository.SaveChangesAsync();

        return true;
    }

    private async Task EnsureProjectMemberAsync(
        Guid projectId,
        Guid requesterId)
    {
        var role = await _repository.GetProjectRoleAsync(
            projectId,
            requesterId);

        if (role == null)
            throw new UnauthorizedAccessException(
                "You are not a member of this project.");
    }

    private async Task EnsureProductOwnerAsync(
        Guid projectId,
        Guid requesterId)
    {
        var role = await _repository.GetProjectRoleAsync(
            projectId,
            requesterId);

        if (role != ProjectRole.ProductOwner)
            throw new UnauthorizedAccessException(
                "Only ProductOwner can perform this action.");
    }

    private async Task EnsureManagerRoleAsync(
        Guid projectId,
        Guid requesterId)
    {
        var role = await _repository.GetProjectRoleAsync(
            projectId,
            requesterId);

        if (role != ProjectRole.ProductOwner &&
            role != ProjectRole.ScrumMaster)
        {
            throw new UnauthorizedAccessException(
                "Only ProductOwner or ScrumMaster can manage Sprints.");
        }
    }

    private static void ValidateSprintData(
        string name,
        string goal,
        DateTime startDate,
        DateTime endDate)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Sprint name is required.");

        if (name.Trim().Length > 200)
            throw new ArgumentException(
                "Sprint name cannot exceed 200 characters.");

        if (goal != null && goal.Trim().Length > 1000)
            throw new ArgumentException(
                "Sprint goal cannot exceed 1000 characters.");

        if (endDate <= startDate)
            throw new ArgumentException(
                "Sprint end date must be after its start date.");
    }

    private static SprintResponseDto MapToDto(Sprint sprint)
    {
        return new SprintResponseDto
        {
            Id = sprint.Id,
            Name = sprint.Name,
            Goal = sprint.Goal,
            StartDate = sprint.StartDate,
            EndDate = sprint.EndDate,
            Status = sprint.Status,
            ProjectId = sprint.ProjectId,
            CreatedAt = sprint.CreatedAt
        };
    }
}