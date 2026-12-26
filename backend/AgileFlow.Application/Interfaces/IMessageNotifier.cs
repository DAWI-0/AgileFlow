
using AgileFlow.Application.DTOs;

namespace AgileFlow.Application.Interfaces;

public interface IMessageNotifier
{
    Task NotifyProjectAsync(
        Guid projectId,
        MessageResponseDto message);
}
