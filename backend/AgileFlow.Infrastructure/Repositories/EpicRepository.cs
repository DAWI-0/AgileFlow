
using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;
using AgileFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgileFlow.Infrastructure.Repositories;

public class EpicRepository : IEpicRepository
{
    private readonly AgileFlowDbContext _context;

    public EpicRepository(AgileFlowDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ProjectExistsAsync(Guid projectId)
    {
        return await _context.Projects
            .AnyAsync(p => p.Id == projectId);
    }

    public async Task<bool> IsProjectMemberAsync(
        Guid projectId,
        Guid userId)
    {
        return await _context.ProjectMembers
            .AnyAsync(m =>
                m.ProjectId == projectId &&
                m.UserId == userId);
    }

    public async Task<ProjectRole?> GetProjectRoleAsync(
        Guid projectId,
        Guid userId)
    {
        return await _context.ProjectMembers
            .Where(m =>
                m.ProjectId == projectId &&
                m.UserId == userId)
            .Select(m => (ProjectRole?)m.Role)
            .FirstOrDefaultAsync();
    }

    public async Task<Epic?> GetByIdAsync(Guid epicId)
    {
        return await _context.Epics
            .FirstOrDefaultAsync(e => e.Id == epicId);
    }

    public async Task<List<Epic>> GetAllByProjectIdAsync(
        Guid projectId)
    {
        return await _context.Epics
            .Where(e => e.ProjectId == projectId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(Epic epic)
    {
        await _context.Epics.AddAsync(epic);
    }

    public Task DeleteAsync(Epic epic)
    {
        _context.Epics.Remove(epic);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
