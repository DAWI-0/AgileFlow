using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;
using AgileFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgileFlow.Infrastructure.Repositories;

public class SprintRepository : ISprintRepository
{
    private readonly AgileFlowDbContext _context;

    public SprintRepository(AgileFlowDbContext context)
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
            .Where(m => m.ProjectId == projectId && m.UserId == userId)
            .Select(m => (ProjectRole?)m.Role)
            .FirstOrDefaultAsync();
    }

    public async Task<Sprint?> GetByIdAsync(Guid sprintId)
    {
        return await _context.Sprints
            .FirstOrDefaultAsync(s => s.Id == sprintId);
    }

    public async Task<List<Sprint>> GetAllByProjectIdAsync(Guid projectId)
    {
        return await _context.Sprints
            .Where(s => s.ProjectId == projectId)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync();
    }

    public async Task<bool> HasActiveSprintAsync(Guid projectId)
    {
        return await _context.Sprints
            .AnyAsync(s =>
                s.ProjectId == projectId &&
                s.Status == SprintStatus.Active);
    }

    public async Task<bool> HasActiveSprintAsync(
        Guid projectId,
        Guid excludedSprintId)
    {
        return await _context.Sprints
            .AnyAsync(s =>
                s.ProjectId == projectId &&
                s.Id != excludedSprintId &&
                s.Status == SprintStatus.Active);
    }

    public async Task AddAsync(Sprint sprint)
    {
        await _context.Sprints.AddAsync(sprint);
    }

    public Task DeleteAsync(Sprint sprint)
    {
        _context.Sprints.Remove(sprint);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}