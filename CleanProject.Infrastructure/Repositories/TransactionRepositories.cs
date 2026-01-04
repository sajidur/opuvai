using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;
using CleanProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanProject.Infrastructure.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly ApplicationDbContext _context;
    public ExpenseRepository(ApplicationDbContext context) { _context = context; }
    
    public async Task<Expense> AddAsync(Expense entity) 
    { 
        _context.Expenses.Add(entity); 
        await _context.SaveChangesAsync(); 
        return entity; 
    }

    public async Task<Expense> UpdateAsync(Expense entity)
    {
        _context.Expenses.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<Expense?> GetByIdAsync(int expenseId)
    {
        return await _context.Expenses.FindAsync(expenseId);
    }

    public async Task<IEnumerable<Expense>> GetListAsync(int projectId, int areaOfficeId, DateTime? date)
    {
        var query = _context.Expenses
            .Include(e => e.Project)
            .Include(e => e.Ledger)
            .Where(e => e.ProjectID == projectId && e.AreaOfficeID == areaOfficeId);

        if (date.HasValue)
        {
            query = query.Where(e => e.ExpenseDate.Date == date.Value.Date);
        }

        return await query.ToListAsync();
    }

    public async Task<IEnumerable<Expense>> GetProjectListAsync(int projectId, DateTime? date)
    {
        var query = _context.Expenses
            .Include(e => e.Project)
            .Include(e => e.Ledger)
            .Where(e => e.ProjectID == projectId);

        if (date.HasValue)
        {
            query = query.Where(e => e.ExpenseDate.Date == date.Value.Date);
        }

        return await query.ToListAsync();
    }

    public async Task DeleteAsync(int expenseId)
    {
        var expense = await _context.Expenses.FindAsync(expenseId);
        if (expense != null)
        {
            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
        }
    }
}

public class ProjectWithAreaRepository : IProjectWithAreaRepository
{
    private readonly ApplicationDbContext _context;
    public ProjectWithAreaRepository(ApplicationDbContext context) { _context = context; }
    public async Task<ProjectWithArea> AddAsync(ProjectWithArea entity) { _context.ProjectWithAreas.Add(entity); await _context.SaveChangesAsync(); return entity; }
}

public class UserProjectMappingRepository : IUserProjectMappingRepository
{
    private readonly ApplicationDbContext _context;
    public UserProjectMappingRepository(ApplicationDbContext context) { _context = context; }
    
    public async Task<UserProjectMapping> AddAsync(UserProjectMapping entity) 
    { 
        _context.UserProjectMappings.Add(entity); 
        await _context.SaveChangesAsync(); 
        return entity; 
    }

    public async Task<bool> IsValidMappingAsync(int userId, int projectId, int areaOfficeId)
    {
        return await _context.UserProjectMappings
            .AnyAsync(m => m.UserID == userId && m.ProjectID == projectId && m.AreaOfficeID == areaOfficeId);
    }

    public async Task<IEnumerable<UserProjectMapping>> GetMappingsAsync(int userId, int? projectId)
    {
        var query = _context.UserProjectMappings
            .Include(m => m.Project)
            .Include(m => m.AreaOffice)
            .Where(m => m.UserID == userId);

        if (projectId.HasValue)
        {
            query = query.Where(m => m.ProjectID == projectId.Value);
        }

        return await query.ToListAsync();
    }
}
