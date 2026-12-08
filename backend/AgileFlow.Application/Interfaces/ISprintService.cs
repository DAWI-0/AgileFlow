using AgileFlow.Application.DTOs;

namespace AgileFlow.Application.Interfaces;

public interface ISprintService
{
    Task<SprintResponseDto> CreateSprintAsync(
        Guid projectId,
        CreateSprintDto dto,
        Guid requesterId);

    Task<SprintResponseDto?> GetSprintByIdAsync(
        Guid sprintId,
        Guid requesterId);

    Task<List<SprintResponseDto>> GetSprintsByProjectIdAsync(
        Guid projectId,
        Guid requesterId);

    Task<bool> UpdateSprintAsync(
        Guid sprintId,
        UpdateSprintDto dto,
        Guid requesterId);

    Task<bool> StartSprintAsync(
        Guid sprintId,
        Guid requesterId);

    Task<bool> CompleteSprintAsync(
        Guid sprintId,
        Guid requesterId);

    Task<bool> DeleteSprintAsync(
        Guid sprintId,
        Guid requesterId);
}