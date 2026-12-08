using AgileFlow.Application.DTOs;

namespace AgileFlow.Application.Interfaces;

public interface IProjectMemberService
{
    Task<ProjectMemberResponseDto> AddMemberAsync(
        Guid projectId,
        AddProjectMemberDto dto,
        Guid requesterId);

    Task<List<ProjectMemberResponseDto>> GetMembersAsync(
        Guid projectId,
        Guid requesterId);

    Task<bool> UpdateMemberRoleAsync(
        Guid projectId,
        Guid memberId,
        AddProjectMemberDto dto,
        Guid requesterId);

    Task<bool> RemoveMemberAsync(
        Guid projectId,
        Guid memberId,
        Guid requesterId);
}