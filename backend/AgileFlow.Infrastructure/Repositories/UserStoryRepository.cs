using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;
using AgileFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgileFlow.Infrastructure.Repositories;

public class UserStoryRepository : IUserStoryRepository
{
    private readonly AgileFlowDbContext _context;

    public UserStoryRepository(AgileFlowDbContext context)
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

    public async Task<Guid?> GetFeatureProjectIdAsync(Guid featureId)
    {
        return await _context.Features
            .Where(f => f.Id == featureId)
            .Select(f => (Guid?)f.Epic.ProjectId)
            .FirstOrDefaultAsync();
    }

    public async Task<Guid?> GetSprintProjectIdAsync(Guid sprintId)
    {
        return await _context.Sprints
            .Where(s => s.Id == sprintId)
            .Select(s => (Guid?)s.ProjectId)
            .FirstOrDefaultAsync();
    }

    public async Task<UserStory?> GetByIdAsync(Guid userStoryId)
    {
        return await _context.UserStories
            .FirstOrDefaultAsync(us => us.Id == userStoryId);
    }

    public async Task<List<UserStory>> GetAllByProjectIdAsync(
        Guid projectId)
    {
        return await _context.UserStories
            .Where(us => us.ProjectId == projectId)
            .OrderBy(us => us.Position)
            .ThenByDescending(us => us.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(UserStory userStory)
    {
        await _context.UserStories.AddAsync(userStory);
    }

    public Task DeleteAsync(UserStory userStory)
    {
        _context.UserStories.Remove(userStory);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}