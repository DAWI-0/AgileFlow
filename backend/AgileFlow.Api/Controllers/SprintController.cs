
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgileFlow.Api.Controllers;

[Authorize]
[ApiController]
public class SprintController : ControllerBase
{
    private readonly ISprintService _service;

    public SprintController(ISprintService service)
    {
        _service = service;
    }

    private Guid GetCurrentUserId()
    {
        return Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );
    }

    [HttpPost("api/projects/{projectId:guid}/sprints")]
    public async Task<IActionResult> CreateSprint(
        Guid projectId,
        [FromBody] CreateSprintDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.CreateSprintAsync(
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

    [HttpGet("api/projects/{projectId:guid}/sprints")]
    public async Task<IActionResult> GetSprints(Guid projectId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.GetSprintsByProjectIdAsync(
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

    [HttpGet("api/sprints/{sprintId:guid}")]
    public async Task<IActionResult> GetSprint(Guid sprintId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.GetSprintByIdAsync(
                sprintId, requesterId);

            if (result == null)
                return NotFound(new { message = "Sprint not found." });

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    [HttpPut("api/sprints/{sprintId:guid}")]
    public async Task<IActionResult> UpdateSprint(
        Guid sprintId,
        [FromBody] UpdateSprintDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.UpdateSprintAsync(
                sprintId, dto, requesterId);

            if (!result)
                return NotFound(new { message = "Sprint not found." });

            return Ok(new { message = "Sprint updated successfully." });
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

    [HttpPatch("api/sprints/{sprintId:guid}/start")]
    public async Task<IActionResult> StartSprint(Guid sprintId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.StartSprintAsync(
                sprintId, requesterId);

            if (!result)
                return NotFound(new { message = "Sprint not found." });

            return Ok(new { message = "Sprint started successfully." });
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

    [HttpPatch("api/sprints/{sprintId:guid}/complete")]
    public async Task<IActionResult> CompleteSprint(Guid sprintId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.CompleteSprintAsync(
                sprintId, requesterId);

            if (!result)
                return NotFound(new { message = "Sprint not found." });

            return Ok(new { message = "Sprint completed successfully." });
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

    [HttpDelete("api/sprints/{sprintId:guid}")]
    public async Task<IActionResult> DeleteSprint(Guid sprintId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.DeleteSprintAsync(
                sprintId, requesterId);

            if (!result)
                return NotFound(new { message = "Sprint not found." });

            return Ok(new { message = "Sprint deleted successfully." });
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
