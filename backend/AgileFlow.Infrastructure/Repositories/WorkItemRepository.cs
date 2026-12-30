
using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;
using AgileFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgileFlow.Infrastructure.Repositories;

public class WorkItemRepository : IWorkItemRepository
{
    private readonly AgileFlowDbContext _context;

    public WorkItemRepository(AgileFlowDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ProjectExistsAsync(Guid projectId)
    {
        return await _context.Projects
            .AnyAsync(p => p.Id == projectId);
    }

    public async Task<ProjectRole?> GetProjectRoleAsync(
        Guid projectId,
        Guid userId)
    {
        return await _context.ProjectMembers
            .Where(pm => pm.ProjectId == projectId && pm.UserId == userId)
            .Select(pm => (ProjectRole?)pm.Role)
            .FirstOrDefaultAsync();
    }

    public async Task<WorkItem?> GetByIdAsync(Guid workItemId)
    {
        return await _context.WorkItems
            .FirstOrDefaultAsync(w => w.Id == workItemId);
    }

    public async Task<List<WorkItem>> GetAllByProjectIdAsync(Guid projectId)
    {
        return await _context.WorkItems
            .Where(w => w.ProjectId == projectId)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<WorkItem>> GetMyWorkItemsAsync(Guid userId)
    {
        return await _context.WorkItems
            .Include(w => w.Project)
            .Where(w => w.AssignedToId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> UserStoryBelongsToProjectAsync(
        Guid userStoryId,
        Guid projectId)
    {
        return await _context.UserStories
            .AnyAsync(us => us.Id == userStoryId && us.ProjectId == projectId);
    }

    public async Task<bool> UserIsProjectMemberAsync(
        Guid projectId,
        Guid userId)
    {
        return await _context.ProjectMembers
            .AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);
    }

    public async Task AddAsync(WorkItem workItem)
    {
        await _context.WorkItems.AddAsync(workItem);
    }

    public Task DeleteAsync(WorkItem workItem)
    {
        _context.WorkItems.Remove(workItem);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
