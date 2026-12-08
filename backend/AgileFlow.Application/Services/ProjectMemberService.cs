
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;

namespace AgileFlow.Application.Services;

public class ProjectMemberService : IProjectMemberService
{
    private readonly IProjectMemberRepository _repository;

    public ProjectMemberService(IProjectMemberRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProjectMemberResponseDto> AddMemberAsync(
        Guid projectId,
        AddProjectMemberDto dto,
        Guid requesterId)
    {
        if (!await _repository.ProjectExistsAsync(projectId))
            throw new KeyNotFoundException("Project not found.");

        await EnsureProductOwnerAsync(projectId, requesterId);

        if (!Enum.IsDefined(typeof(ProjectRole), dto.Role))
            throw new ArgumentException("Invalid project role.");

        if (!await _repository.UserExistsAsync(dto.UserId))
            throw new KeyNotFoundException("User not found.");

        var existingMember = await _repository.GetMemberAsync(
            projectId,
            dto.UserId);

        if (existingMember != null)
            throw new InvalidOperationException(
                "This user is already a member of the project.");

        var member = new ProjectMember
        {
            ProjectId = projectId,
            UserId = dto.UserId,
            Role = dto.Role,
            JoinedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(member);
        await _repository.SaveChangesAsync();

        var addedMember = await _repository.GetMemberAsync(
            projectId,
            dto.UserId);

        return MapToDto(addedMember!);
    }

    public async Task<List<ProjectMemberResponseDto>> GetMembersAsync(
        Guid projectId,
        Guid requesterId)
    {
        if (!await _repository.ProjectExistsAsync(projectId))
            throw new KeyNotFoundException("Project not found.");

        var requester = await _repository.GetMemberAsync(
            projectId,
            requesterId);

        if (requester == null)
            throw new UnauthorizedAccessException(
                "You are not a member of this project.");

        var members = await _repository.GetMembersAsync(projectId);

        return members.Select(MapToDto).ToList();
    }

    public async Task<bool> UpdateMemberRoleAsync(
        Guid projectId,
        Guid memberId,
        AddProjectMemberDto dto,
        Guid requesterId)
    {
        if (!await _repository.ProjectExistsAsync(projectId))
            return false;

        await EnsureProductOwnerAsync(projectId, requesterId);

        if (!Enum.IsDefined(typeof(ProjectRole), dto.Role))
            throw new ArgumentException("Invalid project role.");

        var member = await _repository.GetMemberByIdAsync(
            projectId,
            memberId);

        if (member == null)
            return false;

        if (member.Role == ProjectRole.ProductOwner &&
            dto.Role != ProjectRole.ProductOwner)
        {
            var members = await _repository.GetMembersAsync(projectId);

            var productOwnerCount = members.Count(m =>
                m.Role == ProjectRole.ProductOwner);

            if (productOwnerCount <= 1)
                throw new InvalidOperationException(
                    "The last ProductOwner cannot be demoted.");
        }

        if (member.UserId ==
                await _repository.GetProjectCreatorIdAsync(projectId) &&
            dto.Role != ProjectRole.ProductOwner)
        {
            throw new InvalidOperationException(
                "The project creator must remain ProductOwner.");
        }

        member.Role = dto.Role;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> RemoveMemberAsync(
        Guid projectId,
        Guid memberId,
        Guid requesterId)
    {
        if (!await _repository.ProjectExistsAsync(projectId))
            return false;

        await EnsureProductOwnerAsync(projectId, requesterId);

        var member = await _repository.GetMemberByIdAsync(
            projectId,
            memberId);

        if (member == null)
            return false;

        if (member.UserId ==
            await _repository.GetProjectCreatorIdAsync(projectId))
        {
            throw new InvalidOperationException(
                "The project creator cannot be removed.");
        }

        if (member.Role == ProjectRole.ProductOwner)
        {
            var members = await _repository.GetMembersAsync(projectId);

            var productOwnerCount = members.Count(m =>
                m.Role == ProjectRole.ProductOwner);

            if (productOwnerCount <= 1)
                throw new InvalidOperationException(
                    "The last ProductOwner cannot be removed.");
        }

        await _repository.RemoveAsync(member);
        await _repository.SaveChangesAsync();

        return true;
    }

    private async Task EnsureProductOwnerAsync(
        Guid projectId,
        Guid requesterId)
    {
        var requester = await _repository.GetMemberAsync(
            projectId,
            requesterId);

        if (requester == null ||
            requester.Role != ProjectRole.ProductOwner)
        {
            throw new UnauthorizedAccessException(
                "Only a ProductOwner can perform this operation.");
        }
    }

    private static ProjectMemberResponseDto MapToDto(
        ProjectMember member)
    {
        return new ProjectMemberResponseDto
        {
            Id = member.Id,
            ProjectId = member.ProjectId,
            UserId = member.UserId,
            FirstName = member.User.FirstName,
            LastName = member.User.LastName,
            Email = member.User.Email,
            Role = member.Role,
            JoinedAt = member.JoinedAt
        };
    }
}
