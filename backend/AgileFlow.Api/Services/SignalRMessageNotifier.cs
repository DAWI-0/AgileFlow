
using AgileFlow.Api.Hubs;
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace AgileFlow.Api.Services;

public class SignalRMessageNotifier : IMessageNotifier
{
    private readonly IHubContext<MessageHub> _hubContext;

    public SignalRMessageNotifier(IHubContext<MessageHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyProjectAsync(
        Guid projectId,
        MessageResponseDto message)
    {
        await _hubContext.Clients
            .Group(MessageHub.GetProjectGroupName(projectId))
            .SendAsync("ReceiveMessage", message);
    }
}
