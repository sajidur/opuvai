using CleanProject.Domain.Entities;

namespace CleanProject.Domain.Interfaces;

public interface IBudgetRepository
{
    Task<Budget> AddAsync(Budget entity);
    Task<Budget> UpdateAsync(Budget entity);
    Task<Budget?> GetAsync(int projectId, int areaOfficeId, int ledgerId);
    Task<IEnumerable<Budget>> GetByProjectAsync(int projectId, int ledgerId);
    Task<IEnumerable<Budget>> GetAllAsync();
    Task DeleteAsync(int projectId, int areaOfficeId, int ledgerId);
}
