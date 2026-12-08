
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.Services;

public class EpicService : IEpicService
{
    private readonly IEpicRepository _repository;

    public EpicService(IEpicRepository repository)
    {
        _repository = repository;
    }

    public async Task<EpicResponseDto> CreateEpicAsync(
        Guid projectId,
        CreateEpicDto dto,
        Guid requesterId)
    {
        if (!await _repository.ProjectExistsAsync(projectId))
            throw new KeyNotFoundException("Project not found.");

        await EnsureManagerRoleAsync(projectId, requesterId);

        ValidateEpic(dto);

        var epic = new Epic
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim() ?? string.Empty,
            ProjectId = projectId,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(epic);
        await _repository.SaveChangesAsync();

        return MapToDto(epic);
    }

    public async Task<EpicResponseDto?> GetEpicByIdAsync(
        Guid epicId,
        Guid requesterId)
    {
        var epic = await _repository.GetByIdAsync(epicId);

        if (epic == null)
            return null;

        await EnsureProjectMemberAsync(
            epic.ProjectId,
            requesterId);

        return MapToDto(epic);
    }

    public async Task<List<EpicResponseDto>> GetEpicsByProjectIdAsync(
        Guid projectId,
        Guid requesterId)
    {
        if (!await _repository.ProjectExistsAsync(projectId))
            throw new KeyNotFoundException("Project not found.");

        await EnsureProjectMemberAsync(projectId, requesterId);

        var epics = await _repository.GetAllByProjectIdAsync(projectId);

        return epics.Select(MapToDto).ToList();
    }

    public async Task<bool> UpdateEpicAsync(
        Guid epicId,
        CreateEpicDto dto,
        Guid requesterId)
    {
        var epic = await _repository.GetByIdAsync(epicId);

        if (epic == null)
            return false;

        await EnsureManagerRoleAsync(
            epic.ProjectId,
            requesterId);

        ValidateEpic(dto);

        epic.Name = dto.Name.Trim();
        epic.Description = dto.Description?.Trim() ?? string.Empty;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteEpicAsync(
        Guid epicId,
        Guid requesterId)
    {
        var epic = await _repository.GetByIdAsync(epicId);

        if (epic == null)
            return false;

        await EnsureManagerRoleAsync(
            epic.ProjectId,
            requesterId);

        await _repository.DeleteAsync(epic);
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
                "Only ProductOwner or ScrumMaster can manage Epics.");
        }
    }

    private static void ValidateEpic(CreateEpicDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Epic name is required.");

        if (dto.Name.Trim().Length > 200)
            throw new ArgumentException(
                "Epic name cannot exceed 200 characters.");
    }

    private static EpicResponseDto MapToDto(Epic epic)
    {
        return new EpicResponseDto
        {
            Id = epic.Id,
            Name = epic.Name,
            Description = epic.Description,
            ProjectId = epic.ProjectId,
            CreatedAt = epic.CreatedAt
        };
    }
}
