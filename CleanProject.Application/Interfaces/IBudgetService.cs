using CleanProject.Application.DTOs;

namespace CleanProject.Application.Interfaces;

public interface IBudgetService
{
    Task<BudgetRequest> CreateOrUpdateAsync(BudgetRequest request, string userId);
    Task<BudgetRequest?> GetAsync(int projectId, int areaOfficeId, int ledgerId);
    Task<IEnumerable<BudgetRequest>> GetAllAsync();
    Task DeleteAsync(int projectId, int areaOfficeId, int ledgerId);
}
