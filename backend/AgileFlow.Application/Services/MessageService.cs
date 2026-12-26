
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;

namespace AgileFlow.Application.Services;

public class MessageService : IMessageService
{
    private readonly IMessageRepository _messageRepository;
    private readonly IMessageNotifier _messageNotifier;

    public MessageService(
        IMessageRepository messageRepository,
        IMessageNotifier messageNotifier)
    {
        _messageRepository = messageRepository;
        _messageNotifier = messageNotifier;
    }

    public async Task<MessageResponseDto> SendMessageAsync(
        Guid projectId,
        CreateMessageDto dto,
        Guid senderId)
    {
        if (!await _messageRepository.ProjectExistsAsync(projectId))
            throw new KeyNotFoundException("Project not found.");

        bool isMember = await _messageRepository
            .UserIsProjectMemberAsync(projectId, senderId);

        if (!isMember)
            throw new UnauthorizedAccessException(
                "Only project members can send messages.");

        if (string.IsNullOrWhiteSpace(dto.Content))
            throw new ArgumentException("Message content is required.");

        if (dto.Content.Trim().Length > 2000)
            throw new ArgumentException(
                "Message content cannot exceed 2000 characters.");

        var message = new Message
        {
            Content = dto.Content.Trim(),
            ProjectId = projectId,
            SenderId = senderId,
            SentAt = DateTime.UtcNow
        };

        await _messageRepository.AddAsync(message);
        await _messageRepository.SaveChangesAsync();

        var response = MapToDto(message);

        await _messageNotifier.NotifyProjectAsync(
            projectId,
            response);

        return response;
    }

    public async Task<List<MessageResponseDto>> GetMessagesByProjectIdAsync(
        Guid projectId,
        Guid requesterId)
    {
        if (!await _messageRepository.ProjectExistsAsync(projectId))
            throw new KeyNotFoundException("Project not found.");

        bool isMember = await _messageRepository
            .UserIsProjectMemberAsync(projectId, requesterId);

        if (!isMember)
            throw new UnauthorizedAccessException(
                "Only project members can view messages.");

        var messages = await _messageRepository
            .GetAllByProjectIdAsync(projectId);

        return messages.Select(MapToDto).ToList();
    }

    private static MessageResponseDto MapToDto(Message message)
    {
        return new MessageResponseDto
        {
            Id = message.Id,
            Content = message.Content,
            ProjectId = message.ProjectId,
            SenderId = message.SenderId,
            SentAt = message.SentAt
        };
    }
}
