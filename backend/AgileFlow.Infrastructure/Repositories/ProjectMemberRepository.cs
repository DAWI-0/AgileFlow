
using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgileFlow.Infrastructure.Repositories;

public class ProjectMemberRepository : IProjectMemberRepository
{
    private readonly AgileFlowDbContext _context;

    public ProjectMemberRepository(AgileFlowDbContext context)
    {
        _context = context;
    }
    public async Task<Guid?> GetProjectCreatorIdAsync(Guid projectId)
{
    return await _context.Projects
        .Where(p => p.Id == projectId)
        .Select(p => (Guid?)p.CreatedById)
        .FirstOrDefaultAsync();
}
    public async Task<bool> ProjectExistsAsync(Guid projectId)
    {
        return await _context.Projects
            .AnyAsync(p => p.Id == projectId);
    }

    public async Task<bool> UserExistsAsync(Guid userId)
    {
        return await _context.Users
            .AnyAsync(u => u.Id == userId);
    }

    public async Task<ProjectMember?> GetMemberAsync(
        Guid projectId,
        Guid userId)
    {
        return await _context.ProjectMembers
            .Include(m => m.User)
            .FirstOrDefaultAsync(m =>
                m.ProjectId == projectId &&
                m.UserId == userId);
    }

    public async Task<ProjectMember?> GetMemberByIdAsync(
        Guid projectId,
        Guid memberId)
    {
        return await _context.ProjectMembers
            .Include(m => m.User)
            .FirstOrDefaultAsync(m =>
                m.ProjectId == projectId &&
                m.Id == memberId);
    }

    public async Task<List<ProjectMember>> GetMembersAsync(Guid projectId)
    {
        return await _context.ProjectMembers
            .Include(m => m.User)
            .Where(m => m.ProjectId == projectId)
            .OrderBy(m => m.JoinedAt)
            .ToListAsync();
    }

    public async Task AddAsync(ProjectMember member)
    {
        await _context.ProjectMembers.AddAsync(member);
    }

    public Task RemoveAsync(ProjectMember member)
    {
        _context.ProjectMembers.Remove(member);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
