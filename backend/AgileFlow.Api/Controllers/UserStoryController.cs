
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgileFlow.Api.Controllers;

[Authorize]
[ApiController]
public class UserStoryController : ControllerBase
{
    private readonly IUserStoryService _service;

    public UserStoryController(IUserStoryService service)
    {
        _service = service;
    }

    private Guid GetCurrentUserId()
    {
        return Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );
    }

    [HttpPost("api/projects/{projectId:guid}/user-stories")]
    public async Task<IActionResult> CreateUserStory(
        Guid projectId,
        [FromBody] CreateUserStoryDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.CreateUserStoryAsync(
                projectId, dto, requesterId);

            return StatusCode(201, result);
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
    }

    [HttpGet("api/projects/{projectId:guid}/user-stories")]
    public async Task<IActionResult> GetUserStories(Guid projectId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.GetUserStoriesByProjectIdAsync(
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

    [HttpGet("api/user-stories/{userStoryId:guid}")]
    public async Task<IActionResult> GetUserStory(Guid userStoryId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.GetUserStoryByIdAsync(
                userStoryId, requesterId);

            if (result == null)
                return NotFound(new { message = "UserStory not found." });

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    [HttpPut("api/user-stories/{userStoryId:guid}")]
    public async Task<IActionResult> UpdateUserStory(
        Guid userStoryId,
        [FromBody] UpdateUserStoryDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.UpdateUserStoryAsync(
                userStoryId, dto, requesterId);

            if (!result)
                return NotFound(new { message = "UserStory not found." });

            return Ok(new { message = "UserStory updated successfully." });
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
    }

    [HttpPatch("api/user-stories/{userStoryId:guid}/status")]
    public async Task<IActionResult> UpdateUserStoryStatus(
        Guid userStoryId,
        [FromBody] UpdateUserStoryStatusDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.UpdateUserStoryStatusAsync(
                userStoryId, dto, requesterId);

            if (!result)
                return NotFound(new { message = "UserStory not found." });

            return Ok(new { message = "UserStory status updated successfully." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("api/user-stories/{userStoryId:guid}")]
    public async Task<IActionResult> DeleteUserStory(Guid userStoryId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.DeleteUserStoryAsync(
                userStoryId, requesterId);

            if (!result)
                return NotFound(new { message = "UserStory not found." });

            return Ok(new { message = "UserStory deleted successfully." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }
}
