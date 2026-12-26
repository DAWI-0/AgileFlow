
using AgileFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace AgileFlow.Api.Hubs;

[Authorize]
public class MessageHub : Hub
{
    private readonly IMessageRepository _messageRepository;

    public MessageHub(IMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public async Task JoinProject(Guid projectId)
    {
        var userIdClaim = Context.User?
            .FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out var userId))
            throw new HubException("Invalid user identity.");

        bool projectExists = await _messageRepository
            .ProjectExistsAsync(projectId);

        if (!projectExists)
            throw new HubException("Project not found.");

        bool isMember = await _messageRepository
            .UserIsProjectMemberAsync(projectId, userId);

        if (!isMember)
            throw new HubException(
                "Only project members can join this conversation.");

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            GetProjectGroupName(projectId));
    }

    public async Task LeaveProject(Guid projectId)
    {
        await Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            GetProjectGroupName(projectId));
    }

    public static string GetProjectGroupName(Guid projectId)
    {
        return $"project:{projectId}";
    }
}
