using CleanProject.Application.DTOs;

namespace CleanProject.Application.Interfaces;

public interface IExpenseService
{
    Task<ExpenseRequest> CreateOrUpdateAsync(ExpenseRequest request, string userId);
    Task<IEnumerable<ExpenseResponse>> GetListAsync(int projectId, int areaOfficeId, DateTime? date);
    Task<ExpenseResponse?> GetByIdAsync(int expenseId);
    Task DeleteAsync(int expenseId);
}

public interface IMappingService
{
    Task<ProjectWithAreaRequest> CreateProjectAreaAsync(ProjectWithAreaRequest request, string userId);
    Task<UserProjectMappingRequest> CreateUserMappingAsync(UserProjectMappingRequest request, string userId);
    Task<IEnumerable<MappingResponse>> GetUserMappingsAsync(string userId, int? projectId);
}
