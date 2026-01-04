using CleanProject.Application.DTOs;
using CleanProject.Application.Interfaces;
using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;

namespace CleanProject.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepository;
    public ExpenseService(IExpenseRepository expenseRepository) { _expenseRepository = expenseRepository; }

    public async Task<ExpenseRequest> CreateOrUpdateAsync(ExpenseRequest request, string userId)
    {
        if (request.ExpenseID.HasValue && request.ExpenseID > 0)
        {
            var existing = await _expenseRepository.GetByIdAsync(request.ExpenseID.Value);
            if (existing != null)
            {
                existing.LedgerID = request.LedgerID;
                existing.Amount = request.Amount;
                existing.ExpenseDate = request.ExpenseDate;
                existing.ProjectID = request.ProjectID;
                existing.AreaOfficeID = request.AreaOfficeID;
                existing.VoucherType = request.VoucherType;
                existing.VoucherNo = request.VoucherNo;
                existing.UpdatedBy = userId;
                existing.UpdatedDate = DateTime.Now;
                await _expenseRepository.UpdateAsync(existing);
                return request;
            }
        }

        var expense = new Expense
        {
            ProjectID = request.ProjectID,
            AreaOfficeID = request.AreaOfficeID,
            LedgerID = request.LedgerID,
            Amount = request.Amount,
            ExpenseDate = request.ExpenseDate,
            VoucherType = request.VoucherType,
            VoucherNo = request.VoucherNo,
            CreatedBy = userId
        };
        await _expenseRepository.AddAsync(expense);
        return request;
    }

    public async Task<IEnumerable<ExpenseResponse>> GetListAsync(int projectId, int areaOfficeId, DateTime? date)
    {
        var expenses = await _expenseRepository.GetListAsync(projectId, areaOfficeId, date);
        return expenses.Select(MapToResponse);
    }

    public async Task<ExpenseResponse?> GetByIdAsync(int expenseId)
    {
        var e = await _expenseRepository.GetByIdAsync(expenseId);
        if (e == null) return null;
        return MapToResponse(e);
    }

    public async Task DeleteAsync(int expenseId)
    {
        await _expenseRepository.DeleteAsync(expenseId);
    }

    private ExpenseResponse MapToResponse(Expense e)
    {
        return new ExpenseResponse(
            e.Id,
            e.ExpenseDate,
            e.ProjectID,
            e.Ledger?.LedgerCodeDesc ?? "N/A",
            e.Project?.ProjectDesc ?? "N/A",
            e.VoucherType,
            e.VoucherNo,
            e.Amount,
            e.CreatedBy,
            e.CreatedDate,
            e.UpdatedDate
        );
    }
}

public class MappingService : IMappingService
{
    private readonly IUserProjectMappingRepository _mappingRepository;
    private readonly IProjectWithAreaRepository _projectAreaRepo;

    public MappingService(IUserProjectMappingRepository mappingRepository, IProjectWithAreaRepository projectAreaRepo)
    {
        _mappingRepository = mappingRepository;
        _projectAreaRepo = projectAreaRepo;
    }

    public async Task<ProjectWithAreaRequest> CreateProjectAreaAsync(ProjectWithAreaRequest request, string userId)
    {
        var entity = new ProjectWithArea
        {
            ProjectID = request.ProjectID,
            AreaOfficeID = request.AreaOfficeID,
            CreatedBy = userId
        };
        await _projectAreaRepo.AddAsync(entity);
        return request;
    }

    public async Task<UserProjectMappingRequest> CreateUserMappingAsync(UserProjectMappingRequest request, string userId)
    {
        var entity = new UserProjectMapping
        {
            UserID = request.UserId,
            ProjectID = request.ProjectID,
            AreaOfficeID = request.AreaOfficeID,
            CreatedBy = userId
        };
        await _mappingRepository.AddAsync(entity);
        return request;
    }

    public async Task<IEnumerable<MappingResponse>> GetUserMappingsAsync(string userId, int? projectId)
    {
        if (int.TryParse(userId, out int uId))
        {
            var mappings = await _mappingRepository.GetMappingsAsync(uId, projectId);
            return mappings.Select(m => new MappingResponse(
                uId,
                m.ProjectID,
                m.Project?.ProjectDesc ?? "N/A",
                m.AreaOfficeID,
                m.AreaOffice?.AreaOfficeDesc ?? "N/A"
            ));
        }
        return Enumerable.Empty<MappingResponse>();
    }
}
