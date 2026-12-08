
using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgileFlow.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AgileFlowDbContext _context;

    public ProjectRepository(AgileFlowDbContext context)
    {
        _context = context;
    }

    public async Task<bool> UserExistsAsync(Guid userId)
    {
        return await _context.Users
            .AnyAsync(u => u.Id == userId);
    }

    public async Task<Project?> GetByIdAsync(Guid projectId)
    {
        return await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectId);
    }

    public async Task<Project?> GetByIdForUserAsync(
        Guid projectId,
        Guid userId)
    {
        return await _context.Projects
            .FirstOrDefaultAsync(p =>
                p.Id == projectId &&
                p.Members.Any(m => m.UserId == userId));
    }

    public async Task<List<Project>> GetAllByUserIdAsync(Guid userId)
    {
        return await _context.Projects
            .Where(p => p.Members.Any(m => m.UserId == userId))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(Project project, ProjectMember member)
    {
        await _context.Projects.AddAsync(project);
        await _context.ProjectMembers.AddAsync(member);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Project project)
    {
        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
    }
}
