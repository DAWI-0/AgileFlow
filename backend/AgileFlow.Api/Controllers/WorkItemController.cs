
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgileFlow.Api.Controllers;

[Authorize]
[ApiController]
[Route("api")]
public class WorkItemController : ControllerBase
{
    private readonly IWorkItemService _workItemService;

    public WorkItemController(IWorkItemService workItemService)
    {
        _workItemService = workItemService;
    }

    private Guid GetCurrentUserId()
    {
        return Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );
    }

    [HttpPost("projects/{projectId:guid}/work-items")]
    public async Task<IActionResult> CreateWorkItem(
        Guid projectId,
        [FromBody] CreateWorkItemDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _workItemService.CreateWorkItemAsync(
                projectId, dto, requesterId);

            return CreatedAtAction(
                nameof(GetWorkItem),
                new { workItemId = result.Id },
                result);
        }
        catch (UnauthorizedAccessException)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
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

    [HttpGet("projects/{projectId:guid}/work-items")]
    public async Task<IActionResult> GetWorkItemsByProject(Guid projectId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _workItemService.GetWorkItemsByProjectIdAsync(
                projectId, requesterId);

            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }
    }
    [HttpGet("work-items/my-tasks")]
public async Task<IActionResult> GetMyWorkItems()
{
    try
    {
        var requesterId = GetCurrentUserId();

        var result = await _workItemService.GetMyWorkItemsAsync(
            requesterId);

        return Ok(result);
    }
    catch (UnauthorizedAccessException)
    {
        return StatusCode(StatusCodes.Status403Forbidden);
    }
}

    [HttpGet("work-items/{workItemId:guid}")]
    public async Task<IActionResult> GetWorkItem(Guid workItemId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _workItemService.GetWorkItemByIdAsync(
                workItemId, requesterId);

            if (result == null)
                return NotFound(new { message = "Work item not found." });

            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }
    }

    [HttpPut("work-items/{workItemId:guid}")]
    public async Task<IActionResult> UpdateWorkItem(
        Guid workItemId,
        [FromBody] UpdateWorkItemDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _workItemService.UpdateWorkItemAsync(
                workItemId, dto, requesterId);

            if (!result)
                return NotFound(new { message = "Work item not found." });

            return Ok(new { message = "Work item updated successfully." });
        }
        catch (UnauthorizedAccessException)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("work-items/{workItemId:guid}/status")]
    public async Task<IActionResult> UpdateWorkItemStatus(
        Guid workItemId,
        [FromBody] UpdateWorkItemStatusDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _workItemService.UpdateWorkItemStatusAsync(
                workItemId, dto, requesterId);

            if (!result)
                return NotFound(new { message = "Work item not found." });

            return Ok(new { message = "Work item status updated successfully." });
        }
        catch (UnauthorizedAccessException)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("work-items/{workItemId:guid}")]
    public async Task<IActionResult> DeleteWorkItem(Guid workItemId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _workItemService.DeleteWorkItemAsync(
                workItemId, requesterId);

            if (!result)
                return NotFound(new { message = "Work item not found." });

            return Ok(new { message = "Work item deleted successfully." });
        }
        catch (UnauthorizedAccessException)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }
    }
}
