using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.Services;

public class UserStoryService : IUserStoryService
{
    private readonly IUserStoryRepository _repository;

    public UserStoryService(IUserStoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserStoryResponseDto> CreateUserStoryAsync(
        Guid projectId,
        CreateUserStoryDto dto,
        Guid requesterId)
    {
        if (!await _repository.ProjectExistsAsync(projectId))
            throw new KeyNotFoundException("Project not found.");

        await EnsureProductOwnerAsync(projectId, requesterId);

        ValidateCreateDto(dto);
        await ValidateRelationsAsync(
            projectId,
            dto.FeatureId,
            dto.SprintId);

        var userStory = new UserStory
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim() ?? string.Empty,
            AcceptanceCriteria = dto.AcceptanceCriteria?.Trim() ?? string.Empty,
            StoryPoints = dto.StoryPoints,
            Priority = dto.Priority,
            Position = dto.Position,
            Status = StoryStatus.Backlog,
            FeatureId = dto.FeatureId,
            SprintId = dto.SprintId,
            ProjectId = projectId,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(userStory);
        await _repository.SaveChangesAsync();

        return MapToDto(userStory);
    }

    public async Task<UserStoryResponseDto?> GetUserStoryByIdAsync(
        Guid userStoryId,
        Guid requesterId)
    {
        var userStory = await _repository.GetByIdAsync(userStoryId);

        if (userStory == null)
            return null;

        await EnsureProjectMemberAsync(
            userStory.ProjectId,
            requesterId);

        return MapToDto(userStory);
    }

    public async Task<List<UserStoryResponseDto>> GetUserStoriesByProjectIdAsync(
        Guid projectId,
        Guid requesterId)
    {
        if (!await _repository.ProjectExistsAsync(projectId))
            throw new KeyNotFoundException("Project not found.");

        await EnsureProjectMemberAsync(projectId, requesterId);

        var userStories = await _repository.GetAllByProjectIdAsync(projectId);

        return userStories.Select(MapToDto).ToList();
    }

    public async Task<bool> UpdateUserStoryAsync(
        Guid userStoryId,
        UpdateUserStoryDto dto,
        Guid requesterId)
    {
        var userStory = await _repository.GetByIdAsync(userStoryId);

        if (userStory == null)
            return false;

        await EnsureManagerRoleAsync(
            userStory.ProjectId,
            requesterId);

        ValidateUpdateDto(dto);

        await ValidateRelationsAsync(
            userStory.ProjectId,
            dto.FeatureId,
            dto.SprintId);

        userStory.Title = dto.Title.Trim();
        userStory.Description = dto.Description?.Trim() ?? string.Empty;
        userStory.AcceptanceCriteria =
            dto.AcceptanceCriteria?.Trim() ?? string.Empty;

        userStory.StoryPoints = dto.StoryPoints;
        userStory.Priority = dto.Priority;
        userStory.Position = dto.Position;

        userStory.FeatureId = dto.FeatureId;
        userStory.SprintId = dto.SprintId;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateUserStoryStatusAsync(
        Guid userStoryId,
        UpdateUserStoryStatusDto dto,
        Guid requesterId)
    {
        var userStory = await _repository.GetByIdAsync(userStoryId);

        if (userStory == null)
            return false;

        await EnsureProjectMemberAsync(
            userStory.ProjectId,
            requesterId);

        if (dto == null || !Enum.IsDefined(typeof(StoryStatus), dto.Status))
            throw new ArgumentException("Invalid UserStory status.");

        userStory.Status = dto.Status;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteUserStoryAsync(
        Guid userStoryId,
        Guid requesterId)
    {
        var userStory = await _repository.GetByIdAsync(userStoryId);

        if (userStory == null)
            return false;

        await EnsureProductOwnerAsync(
            userStory.ProjectId,
            requesterId);

        await _repository.DeleteAsync(userStory);
        await _repository.SaveChangesAsync();

        return true;
    }

    private async Task ValidateRelationsAsync(
        Guid projectId,
        Guid? featureId,
        Guid? sprintId)
    {
        if (featureId.HasValue)
        {
            var featureProjectId =
                await _repository.GetFeatureProjectIdAsync(featureId.Value);

            if (featureProjectId == null)
                throw new KeyNotFoundException("Feature not found.");

            if (featureProjectId.Value != projectId)
                throw new ArgumentException(
                    "Feature must belong to the same project.");
        }

        if (sprintId.HasValue)
        {
            var sprintProjectId =
                await _repository.GetSprintProjectIdAsync(sprintId.Value);

            if (sprintProjectId == null)
                throw new KeyNotFoundException("Sprint not found.");

            if (sprintProjectId.Value != projectId)
                throw new ArgumentException(
                    "Sprint must belong to the same project.");
        }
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

    private async Task EnsureProductOwnerAsync(
        Guid projectId,
        Guid requesterId)
    {
        var role = await _repository.GetProjectRoleAsync(
            projectId,
            requesterId);

        if (role != ProjectRole.ProductOwner)
        {
            throw new UnauthorizedAccessException(
                "Only ProductOwner can perform this action.");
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
                "Only ProductOwner or ScrumMaster can manage UserStory details.");
        }
    }

    private static void ValidateCreateDto(CreateUserStoryDto dto)
    {
        if (dto == null)
            throw new ArgumentException("UserStory data is required.");

        ValidateCommonFields(
            dto.Title,
            dto.StoryPoints,
            dto.Priority);

        if (dto.Position < 0)
            throw new ArgumentException(
                "Position cannot be negative.");
    }

    private static void ValidateUpdateDto(UpdateUserStoryDto dto)
    {
        if (dto == null)
            throw new ArgumentException("UserStory data is required.");

        ValidateCommonFields(
            dto.Title,
            dto.StoryPoints,
            dto.Priority);

        if (dto.Position < 0)
            throw new ArgumentException(
                "Position cannot be negative.");
    }

    private static void ValidateCommonFields(
        string title,
        int storyPoints,
        StoryPriority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("UserStory title is required.");

        if (title.Trim().Length > 300)
            throw new ArgumentException(
                "UserStory title cannot exceed 300 characters.");

        if (storyPoints < 0)
            throw new ArgumentException(
                "StoryPoints cannot be negative.");

        if (!Enum.IsDefined(typeof(StoryPriority), priority))
            throw new ArgumentException("Invalid UserStory priority.");
    }

    private static UserStoryResponseDto MapToDto(UserStory userStory)
    {
        return new UserStoryResponseDto
        {
            Id = userStory.Id,
            Title = userStory.Title,
            Description = userStory.Description,
            AcceptanceCriteria = userStory.AcceptanceCriteria,
            StoryPoints = userStory.StoryPoints,
            Status = userStory.Status,
            Priority = userStory.Priority,
            Position = userStory.Position,
            FeatureId = userStory.FeatureId,
            ProjectId = userStory.ProjectId,
            SprintId = userStory.SprintId,
            CreatedAt = userStory.CreatedAt
        };
    }
}