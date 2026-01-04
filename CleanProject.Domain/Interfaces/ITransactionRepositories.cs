using CleanProject.Domain.Entities;

namespace CleanProject.Domain.Interfaces;

public interface IUserProjectMappingRepository
{
    Task<UserProjectMapping> AddAsync(UserProjectMapping entity);
    Task<bool> IsValidMappingAsync(int userId, int projectId, int areaOfficeId);
    Task<IEnumerable<UserProjectMapping>> GetMappingsAsync(int userId, int? projectId);
}

public interface IExpenseRepository
{
    Task<Expense> AddAsync(Expense entity);
    Task<Expense> UpdateAsync(Expense entity);
    Task<Expense?> GetByIdAsync(int expenseId);
    Task<IEnumerable<Expense>> GetListAsync(int projectId, int areaOfficeId, DateTime? date);
    Task<IEnumerable<Expense>> GetProjectListAsync(int projectId, DateTime? date);
    Task DeleteAsync(int expenseId);
}

public interface IProjectWithAreaRepository
{
    Task<ProjectWithArea> AddAsync(ProjectWithArea entity);
}
