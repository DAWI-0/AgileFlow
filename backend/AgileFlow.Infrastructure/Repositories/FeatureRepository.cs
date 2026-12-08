using AgileFlow.Application.Interfaces;
using AgileFlow.Domain.Entities;
using AgileFlow.Domain.Enums;
using AgileFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgileFlow.Infrastructure.Repositories;

public class FeatureRepository : IFeatureRepository
{
    private readonly AgileFlowDbContext _context;

    public FeatureRepository(AgileFlowDbContext context)
    {
        _context = context;
    }

    public async Task<bool> EpicExistsAsync(Guid epicId)
    {
        return await _context.Epics.AnyAsync(e => e.Id == epicId);
    }

    public async Task<Guid?> GetEpicProjectIdAsync(Guid epicId)
    {
        return await _context.Epics
            .Where(e => e.Id == epicId)
            .Select(e => (Guid?)e.ProjectId)
            .FirstOrDefaultAsync();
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

    public async Task<Feature?> GetByIdAsync(Guid featureId)
    {
        return await _context.Features
            .Include(f => f.Epic)
            .FirstOrDefaultAsync(f => f.Id == featureId);
    }

    public async Task<List<Feature>> GetAllByEpicIdAsync(Guid epicId)
    {
        return await _context.Features
            .Where(f => f.EpicId == epicId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(Feature feature)
    {
        await _context.Features.AddAsync(feature);
    }

    public Task DeleteAsync(Feature feature)
    {
        _context.Features.Remove(feature);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}