using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;
using CleanProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanProject.Infrastructure.Repositories;

public class BudgetRepository : IBudgetRepository
{
    private readonly ApplicationDbContext _context;
    public BudgetRepository(ApplicationDbContext context) { _context = context; }

    public async Task<Budget> AddAsync(Budget entity) { _context.Budgets.Add(entity); await _context.SaveChangesAsync(); return entity; }
    public async Task<Budget> UpdateAsync(Budget entity) { _context.Budgets.Update(entity); await _context.SaveChangesAsync(); return entity; }
    public async Task<Budget?> GetAsync(int projectId, int areaOfficeId, int ledgerId)
    {
        return await _context.Budgets.FirstOrDefaultAsync(b => b.ProjectID == projectId && b.AreaOfficeID == areaOfficeId && b.LedgerID == ledgerId);
    }
    public async Task<IEnumerable<Budget>> GetByProjectAsync(int projectId, int ledgerId)
    {
        return await _context.Budgets.Where(b => b.ProjectID == projectId && b.LedgerID == ledgerId).ToListAsync();
    }
    public async Task<IEnumerable<Budget>> GetAllAsync() { return await _context.Budgets.ToListAsync(); }
    public async Task DeleteAsync(int projectId, int areaOfficeId, int ledgerId)
    {
        var budget = await GetAsync(projectId, areaOfficeId, ledgerId);
        if (budget != null)
        {
            _context.Budgets.Remove(budget);
            await _context.SaveChangesAsync();
        }
    }
}
