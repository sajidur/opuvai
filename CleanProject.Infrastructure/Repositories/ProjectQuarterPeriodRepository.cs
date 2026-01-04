using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;
using CleanProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanProject.Infrastructure.Repositories;

public class ProjectQuarterPeriodRepository : IProjectQuarterPeriodRepository
{
    private readonly ApplicationDbContext _context;

    public ProjectQuarterPeriodRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProjectQuarterPeriod> AddAsync(ProjectQuarterPeriod entity)
    {
        _context.ProjectQuarterPeriods.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ProjectQuarterPeriod> UpdateAsync(ProjectQuarterPeriod entity)
    {
        _context.ProjectQuarterPeriods.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ProjectQuarterPeriod?> GetByProjectIdAsync(int projectId)
    {
        return await _context.ProjectQuarterPeriods.FirstOrDefaultAsync(p => p.ProjectID == projectId);
    }

    public async Task DeleteAsync(int projectId)
    {
        var entity = await GetByProjectIdAsync(projectId);
        if (entity != null)
        {
            _context.ProjectQuarterPeriods.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
