using AgileFlow.Domain.Entities;

namespace AgileFlow.Application.Interfaces;

public interface IMessageRepository
{
    Task<bool> ProjectExistsAsync(Guid projectId);

    Task<bool> UserIsProjectMemberAsync(Guid projectId, Guid userId);

    Task<List<Message>> GetAllByProjectIdAsync(Guid projectId);

    Task AddAsync(Message message);

    Task SaveChangesAsync();
}