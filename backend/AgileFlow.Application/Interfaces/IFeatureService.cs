using AgileFlow.Application.DTOs;

namespace AgileFlow.Application.Interfaces;

public interface IFeatureService
{
    Task<FeatureResponseDto> CreateFeatureAsync(
        Guid epicId,
        CreateFeatureDto dto,
        Guid requesterId);

    Task<FeatureResponseDto?> GetFeatureByIdAsync(
        Guid featureId,
        Guid requesterId);

    Task<List<FeatureResponseDto>> GetFeaturesByEpicIdAsync(
        Guid epicId,
        Guid requesterId);

    Task<bool> UpdateFeatureAsync(
        Guid featureId,
        CreateFeatureDto dto,
        Guid requesterId);

    Task<bool> DeleteFeatureAsync(
        Guid featureId,
        Guid requesterId);
}