using AgileFlow.Application.DTOs;

namespace AgileFlow.Application.Interfaces;

public interface IUserStoryService
{
    Task<UserStoryResponseDto> CreateUserStoryAsync(
        Guid projectId,
        CreateUserStoryDto dto,
        Guid requesterId);

    Task<UserStoryResponseDto?> GetUserStoryByIdAsync(
        Guid userStoryId,
        Guid requesterId);

    Task<List<UserStoryResponseDto>> GetUserStoriesByProjectIdAsync(
        Guid projectId,
        Guid requesterId);

    Task<bool> UpdateUserStoryAsync(
        Guid userStoryId,
        UpdateUserStoryDto dto,
        Guid requesterId);

    Task<bool> UpdateUserStoryStatusAsync(
        Guid userStoryId,
        UpdateUserStoryStatusDto dto,
        Guid requesterId);

    Task<bool> DeleteUserStoryAsync(
        Guid userStoryId,
        Guid requesterId);
}