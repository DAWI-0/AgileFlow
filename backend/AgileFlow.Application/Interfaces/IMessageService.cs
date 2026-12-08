using AgileFlow.Application.DTOs;

namespace AgileFlow.Application.Interfaces;

public interface IMessageService
{
    Task<MessageResponseDto> SendMessageAsync(
        Guid projectId,
        CreateMessageDto dto,
        Guid senderId);

    Task<List<MessageResponseDto>> GetMessagesByProjectIdAsync(
        Guid projectId,
        Guid requesterId);
}