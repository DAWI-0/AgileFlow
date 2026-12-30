using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.Services;

public class WorkItemService : IWorkItemService
{
    private readonly IWorkItemRepository _repository;

    public WorkItemService(IWorkItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<WorkItemResponseDto> CreateWorkItemAsync(
        Guid projectId,
        CreateWorkItemDto dto,
        Guid requesterId)
    {
        var role = await _repository.GetProjectRoleAsync(projectId, requesterId);

        if (role == null)
            throw new UnauthorizedAccessException("You are not a member of this project.");

        ValidateWorkItemData(dto.Title, dto.Description);
        ValidateEnum(dto.Type, "Work item type");
        ValidateEnum(dto.Priority, "Work item priority");

        if (dto.UserStoryId.HasValue)
        {
            var storyExists = await _repository.UserStoryBelongsToProjectAsync(
                dto.UserStoryId.Value, projectId);

            if (!storyExists)
                throw new ArgumentException("The user story does not belong to this project.");
        }

        if (dto.AssignedToId.HasValue)
        {
            var isMember = await _repository.UserIsProjectMemberAsync(
                projectId, dto.AssignedToId.Value);

            if (!isMember)
                throw new ArgumentException("The assigned user must be a member of this project.");
        }

        var workItem = new WorkItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim() ?? string.Empty,
            Type = dto.Type,
            Status = WorkItemStatus.ToDo,
            Priority = dto.Priority,
            ProjectId = projectId,
            UserStoryId = dto.UserStoryId,
            AssignedToId = dto.AssignedToId,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(workItem);
        await _repository.SaveChangesAsync();

        var createdWorkItem = await _repository.GetByIdAsync(workItem.Id);
        return MapToDto(createdWorkItem ?? workItem);
    }

    public async Task<WorkItemResponseDto?> GetWorkItemByIdAsync(
        Guid workItemId,
        Guid requesterId)
    {
        var workItem = await _repository.GetByIdAsync(workItemId);

        if (workItem == null)
            return null;

        var role = await _repository.GetProjectRoleAsync(
            workItem.ProjectId, requesterId);

        if (role == null)
            throw new UnauthorizedAccessException("You are not a member of this project.");

        return MapToDto(workItem);
    }

    public async Task<List<WorkItemResponseDto>> GetWorkItemsByProjectIdAsync(
        Guid projectId,
        Guid requesterId)
    {
        var role = await _repository.GetProjectRoleAsync(projectId, requesterId);

        if (role == null)
            throw new UnauthorizedAccessException("You are not a member of this project.");

        var workItems = await _repository.GetAllByProjectIdAsync(projectId);

        return workItems.Select(MapToDto).ToList();
    }

    public async Task<List<WorkItemResponseDto>> GetMyWorkItemsAsync(Guid requesterId)
    {
        var workItems = await _repository.GetMyWorkItemsAsync(requesterId);
        return workItems.Select(MapToDto).ToList();
    }

    public async Task<bool> UpdateWorkItemAsync(
        Guid workItemId,
        UpdateWorkItemDto dto,
        Guid requesterId)
    {
        var workItem = await _repository.GetByIdAsync(workItemId);

        if (workItem == null)
            return false;

        var role = await _repository.GetProjectRoleAsync(
            workItem.ProjectId, requesterId);

        if (role == null)
            throw new UnauthorizedAccessException("You are not a member of this project.");

        if (role != ProjectRole.ProductOwner && role != ProjectRole.ScrumMaster)
            throw new UnauthorizedAccessException(
                "Only Product Owners and Scrum Masters can update work item details.");

        ValidateWorkItemData(dto.Title, dto.Description);
        ValidateEnum(dto.Type, "Work item type");
        ValidateEnum(dto.Priority, "Work item priority");

        if (dto.UserStoryId.HasValue)
        {
            var storyExists = await _repository.UserStoryBelongsToProjectAsync(
                dto.UserStoryId.Value, workItem.ProjectId);

            if (!storyExists)
                throw new ArgumentException("The user story does not belong to this project.");
        }

        if (dto.AssignedToId.HasValue)
        {
            var isMember = await _repository.UserIsProjectMemberAsync(
                workItem.ProjectId, dto.AssignedToId.Value);

            if (!isMember)
                throw new ArgumentException("The assigned user must be a member of this project.");
        }

        workItem.Title = dto.Title.Trim();
        workItem.Description = dto.Description?.Trim() ?? string.Empty;
        workItem.Type = dto.Type;
        workItem.Priority = dto.Priority;
        workItem.UserStoryId = dto.UserStoryId;
        workItem.AssignedToId = dto.AssignedToId;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateWorkItemStatusAsync(
        Guid workItemId,
        UpdateWorkItemStatusDto dto,
        Guid requesterId)
    {
        var workItem = await _repository.GetByIdAsync(workItemId);

        if (workItem == null)
            return false;

        var role = await _repository.GetProjectRoleAsync(
            workItem.ProjectId, requesterId);

        if (role == null)
            throw new UnauthorizedAccessException("You are not a member of this project.");

        ValidateEnum(dto.Status, "Work item status");

        workItem.Status = dto.Status;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteWorkItemAsync(
        Guid workItemId,
        Guid requesterId)
    {
        var workItem = await _repository.GetByIdAsync(workItemId);

        if (workItem == null)
            return false;

        var role = await _repository.GetProjectRoleAsync(
            workItem.ProjectId, requesterId);

        if (role == null)
            throw new UnauthorizedAccessException("You are not a member of this project.");

        if (role != ProjectRole.ProductOwner && role != ProjectRole.ScrumMaster)
            throw new UnauthorizedAccessException(
                "Only Product Owners and Scrum Masters can delete work items.");

        await _repository.DeleteAsync(workItem);
        await _repository.SaveChangesAsync();

        return true;
    }

    private static void ValidateWorkItemData(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Work item title is required.");

        if (title.Trim().Length > 300)
            throw new ArgumentException("Work item title cannot exceed 300 characters.");

        if (description != null && description.Length > 2000)
            throw new ArgumentException("Work item description cannot exceed 2000 characters.");
    }

    private static void ValidateEnum<TEnum>(TEnum value, string fieldName)
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(typeof(TEnum), value))
            throw new ArgumentException($"Invalid {fieldName}.");
    }

    private static WorkItemResponseDto MapToDto(WorkItem workItem)
    {
        return new WorkItemResponseDto
        {
            Id = workItem.Id,
            Title = workItem.Title,
            Description = workItem.Description,
            Type = workItem.Type,
            Status = workItem.Status,
            Priority = workItem.Priority,
            ProjectId = workItem.ProjectId,
            ProjectName = workItem.Project?.Name ?? string.Empty,
            UserStoryId = workItem.UserStoryId,
            AssignedToId = workItem.AssignedToId,
            CreatedAt = workItem.CreatedAt
        };
    }
}
