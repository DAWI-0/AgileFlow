
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgileFlow.Api.Controllers;

[Authorize]
[ApiController]
[Route("api")]
public class MessageController : ControllerBase
{
    private readonly IMessageService _messageService;

    public MessageController(IMessageService messageService)
    {
        _messageService = messageService;
    }

    private Guid GetCurrentUserId()
    {
        return Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );
    }

    [HttpPost("projects/{projectId:guid}/messages")]
    public async Task<IActionResult> SendMessage(
        Guid projectId,
        [FromBody] CreateMessageDto dto)
    {
        try
        {
            var senderId = GetCurrentUserId();

            var result = await _messageService.SendMessageAsync(
                projectId,
                dto,
                senderId);

            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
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

    [HttpGet("projects/{projectId:guid}/messages")]
    public async Task<IActionResult> GetMessages(Guid projectId)
    {
        try
        {
            var requesterId = GetCurrentUserId();

            var result = await _messageService
                .GetMessagesByProjectIdAsync(projectId, requesterId);

            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedAccessException)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }
    }
}
