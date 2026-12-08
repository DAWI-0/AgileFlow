
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgileFlow.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/projects/{projectId:guid}/members")]
public class ProjectMemberController : ControllerBase
{
    private readonly IProjectMemberService _service;

    public ProjectMemberController(IProjectMemberService service)
    {
        _service = service;
    }

    private Guid GetCurrentUserId()
    {
        return Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );
    }

    [HttpPost]
    public async Task<IActionResult> AddMember(
        Guid projectId,
        [FromBody] AddProjectMemberDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.AddMemberAsync(
                projectId, dto, requesterId);

            return CreatedAtAction(
                nameof(GetMembers),
                new { projectId },
                result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetMembers(Guid projectId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.GetMembersAsync(
                projectId, requesterId);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    [HttpPut("{memberId:guid}")]
    public async Task<IActionResult> UpdateMemberRole(
        Guid projectId,
        Guid memberId,
        [FromBody] AddProjectMemberDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.UpdateMemberRoleAsync(
                projectId, memberId, dto, requesterId);

            if (!result)
                return NotFound(new { message = "Project or member not found." });

            return Ok(new { message = "Member role updated successfully." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{memberId:guid}")]
    public async Task<IActionResult> RemoveMember(
        Guid projectId,
        Guid memberId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.RemoveMemberAsync(
                projectId, memberId, requesterId);

            if (!result)
                return NotFound(new { message = "Project or member not found." });

            return Ok(new { message = "Member removed successfully." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
