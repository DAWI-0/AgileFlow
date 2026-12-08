
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgileFlow.Api.Controllers;

[Authorize]
[ApiController]
public class FeatureController : ControllerBase
{
    private readonly IFeatureService _service;

    public FeatureController(IFeatureService service)
    {
        _service = service;
    }

    private Guid GetCurrentUserId()
    {
        return Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );
    }

    [HttpPost("api/epics/{epicId:guid}/features")]
    public async Task<IActionResult> CreateFeature(
        Guid epicId,
        [FromBody] CreateFeatureDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.CreateFeatureAsync(
                epicId, dto, requesterId);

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

    [HttpGet("api/epics/{epicId:guid}/features")]
    public async Task<IActionResult> GetFeatures(Guid epicId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.GetFeaturesByEpicIdAsync(
                epicId, requesterId);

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

    [HttpGet("api/features/{featureId:guid}")]
    public async Task<IActionResult> GetFeature(Guid featureId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.GetFeatureByIdAsync(
                featureId, requesterId);

            if (result == null)
                return NotFound(new { message = "Feature not found." });

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    [HttpPut("api/features/{featureId:guid}")]
    public async Task<IActionResult> UpdateFeature(
        Guid featureId,
        [FromBody] CreateFeatureDto dto)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.UpdateFeatureAsync(
                featureId, dto, requesterId);

            if (!result)
                return NotFound(new { message = "Feature not found." });

            return Ok(new { message = "Feature updated successfully." });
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

    [HttpDelete("api/features/{featureId:guid}")]
    public async Task<IActionResult> DeleteFeature(Guid featureId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _service.DeleteFeatureAsync(
                featureId, requesterId);

            if (!result)
                return NotFound(new { message = "Feature not found." });

            return Ok(new { message = "Feature deleted successfully." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }
}
