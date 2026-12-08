using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.Services;

public class FeatureService : IFeatureService
{
    private readonly IFeatureRepository _repository;

    public FeatureService(IFeatureRepository repository)
    {
        _repository = repository;
    }

    public async Task<FeatureResponseDto> CreateFeatureAsync(
        Guid epicId,
        CreateFeatureDto dto,
        Guid requesterId)
    {
        if (!await _repository.EpicExistsAsync(epicId))
            throw new KeyNotFoundException("Epic not found.");

        var projectId = await _repository.GetEpicProjectIdAsync(epicId);

        if (projectId == null)
            throw new KeyNotFoundException("Project not found.");

        await EnsureManagerRoleAsync(projectId.Value, requesterId);

        ValidateFeature(dto);

        var feature = new Feature
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim() ?? string.Empty,
            EpicId = epicId,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(feature);
        await _repository.SaveChangesAsync();

        return MapToDto(feature);
    }

    public async Task<FeatureResponseDto?> GetFeatureByIdAsync(
        Guid featureId,
        Guid requesterId)
    {
        var feature = await _repository.GetByIdAsync(featureId);

        if (feature == null)
            return null;

        await EnsureProjectMemberAsync(
            feature.Epic.ProjectId,
            requesterId);

        return MapToDto(feature);
    }

    public async Task<List<FeatureResponseDto>> GetFeaturesByEpicIdAsync(
        Guid epicId,
        Guid requesterId)
    {
        if (!await _repository.EpicExistsAsync(epicId))
            throw new KeyNotFoundException("Epic not found.");

        var projectId = await _repository.GetEpicProjectIdAsync(epicId);

        if (projectId == null)
            throw new KeyNotFoundException("Project not found.");

        await EnsureProjectMemberAsync(projectId.Value, requesterId);

        var features = await _repository.GetAllByEpicIdAsync(epicId);

        return features.Select(MapToDto).ToList();
    }

    public async Task<bool> UpdateFeatureAsync(
        Guid featureId,
        CreateFeatureDto dto,
        Guid requesterId)
    {
        var feature = await _repository.GetByIdAsync(featureId);

        if (feature == null)
            return false;

        await EnsureManagerRoleAsync(
            feature.Epic.ProjectId,
            requesterId);

        ValidateFeature(dto);

        feature.Name = dto.Name.Trim();
        feature.Description = dto.Description?.Trim() ?? string.Empty;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteFeatureAsync(
        Guid featureId,
        Guid requesterId)
    {
        var feature = await _repository.GetByIdAsync(featureId);

        if (feature == null)
            return false;

        await EnsureManagerRoleAsync(
            feature.Epic.ProjectId,
            requesterId);

        await _repository.DeleteAsync(feature);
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
        {
            throw new UnauthorizedAccessException(
                "You are not a member of this project.");
        }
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
                "Only ProductOwner or ScrumMaster can manage Features.");
        }
    }

    private static void ValidateFeature(CreateFeatureDto dto)
    {
        if (dto == null)
            throw new ArgumentException("Feature data is required.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Feature name is required.");

        if (dto.Name.Trim().Length > 200)
            throw new ArgumentException(
                "Feature name cannot exceed 200 characters.");
    }

    private static FeatureResponseDto MapToDto(Feature feature)
    {
        return new FeatureResponseDto
        {
            Id = feature.Id,
            Name = feature.Name,
            Description = feature.Description,
            EpicId = feature.EpicId,
            CreatedAt = feature.CreatedAt
        };
    }
}