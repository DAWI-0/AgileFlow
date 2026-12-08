
using AgileFlow.Application.DTOs;

namespace AgileFlow.Application.Interfaces;

public interface IEpicService
{
    Task<EpicResponseDto> CreateEpicAsync(
        Guid projectId,
        CreateEpicDto dto,
        Guid requesterId);

    Task<EpicResponseDto?> GetEpicByIdAsync(
        Guid epicId,
        Guid requesterId);

    Task<List<EpicResponseDto>> GetEpicsByProjectIdAsync(
        Guid projectId,
        Guid requesterId);

    Task<bool> UpdateEpicAsync(
        Guid epicId,
        CreateEpicDto dto,
        Guid requesterId);

    Task<bool> DeleteEpicAsync(
        Guid epicId,
        Guid requesterId);
}
