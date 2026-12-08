using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgileFlow.Infrastructure.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly AgileFlowDbContext _context;

    public MessageRepository(AgileFlowDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ProjectExistsAsync(Guid projectId)
    {
        return await _context.Projects
            .AnyAsync(p => p.Id == projectId);
    }

    public async Task<bool> UserIsProjectMemberAsync(
        Guid projectId,
        Guid userId)
    {
        return await _context.ProjectMembers
            .AnyAsync(pm =>
                pm.ProjectId == projectId &&
                pm.UserId == userId);
    }

    public async Task<List<Message>> GetAllByProjectIdAsync(
        Guid projectId)
    {
        return await _context.Messages
            .Where(m => m.ProjectId == projectId)
            .OrderBy(m => m.SentAt)
            .ToListAsync();
    }

    public async Task AddAsync(Message message)
    {
        await _context.Messages.AddAsync(message);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}