
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgileFlow.Api.Controllers;

[Authorize]
[ApiController]
public class EpicController : ControllerBase
{
    private readonly IEpicService _service;

    public EpicController(IEpicService service)
    {
        _service = service;
    }

    private Guid GetCurrentUserId()
    {
        return Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );
    }

    [HttpPost("api/projects/{projectId:guid}/epics")]
    public async Task<IActionResult> CreateEpic(
        Guid projectId,
        [FromBody] CreateEpicDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.CreateEpicAsync(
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

    [HttpGet("api/projects/{projectId:guid}/epics")]
    public async Task<IActionResult> GetEpics(Guid projectId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.GetEpicsByProjectIdAsync(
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

    [HttpGet("api/epics/{epicId:guid}")]
    public async Task<IActionResult> GetEpic(Guid epicId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.GetEpicByIdAsync(
                epicId, requesterId);

            if (result == null)
                return NotFound(new { message = "Epic not found." });

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    [HttpPut("api/epics/{epicId:guid}")]
    public async Task<IActionResult> UpdateEpic(
        Guid epicId,
        [FromBody] CreateEpicDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.UpdateEpicAsync(
                epicId, dto, requesterId);

            if (!result)
                return NotFound(new { message = "Epic not found." });

            return Ok(new { message = "Epic updated successfully." });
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

    [HttpDelete("api/epics/{epicId:guid}")]
    public async Task<IActionResult> DeleteEpic(Guid epicId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.DeleteEpicAsync(
                epicId, requesterId);

            if (!result)
                return NotFound(new { message = "Epic not found." });

            return Ok(new { message = "Epic deleted successfully." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }
}
