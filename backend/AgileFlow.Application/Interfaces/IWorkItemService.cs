using AgileFlow.Application.DTOs;

namespace AgileFlow.Application.Interfaces;

public interface IWorkItemService
{
    Task<WorkItemResponseDto> CreateWorkItemAsync(
        Guid projectId,
        CreateWorkItemDto dto,
        Guid requesterId);

    Task<WorkItemResponseDto?> GetWorkItemByIdAsync(
        Guid workItemId,
        Guid requesterId);

    Task<List<WorkItemResponseDto>> GetWorkItemsByProjectIdAsync(
        Guid projectId,
        Guid requesterId);

    Task<List<WorkItemResponseDto>> GetMyWorkItemsAsync(
        Guid requesterId);

    Task<bool> UpdateWorkItemAsync(
        Guid workItemId,
        UpdateWorkItemDto dto,
        Guid requesterId);

    Task<bool> UpdateWorkItemStatusAsync(
        Guid workItemId,
        UpdateWorkItemStatusDto dto,
        Guid requesterId);

    Task<bool> DeleteWorkItemAsync(
        Guid workItemId,
        Guid requesterId);
}