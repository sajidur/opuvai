using CleanProject.Application.DTOs;
using CleanProject.Application.Interfaces;
using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;

namespace CleanProject.Application.Services;

public class BudgetService : IBudgetService
{
    private readonly IBudgetRepository _budgetRepository;

    public BudgetService(IBudgetRepository budgetRepository)
    {
        _budgetRepository = budgetRepository;
    }

    public async Task<BudgetRequest> CreateOrUpdateAsync(BudgetRequest request, string userId)
    {
        var existingBudget = await _budgetRepository.GetAsync(request.ProjectID, request.AreaOfficeID, request.LedgerID);

        if (existingBudget != null)
        {
            UpdateBudgetFields(existingBudget, request, userId);
            await _budgetRepository.UpdateAsync(existingBudget);
            return request;
        }

        var newBudget = new Budget
        {
            ProjectID = request.ProjectID,
            AreaOfficeID = request.AreaOfficeID,
            LedgerID = request.LedgerID,
            Remarks = request.Remarks ?? string.Empty,
            CreatedBy = userId
        };
        UpdateBudgetFields(newBudget, request, userId);
        await _budgetRepository.AddAsync(newBudget);
        return request;
    }

    public async Task<BudgetRequest?> GetAsync(int projectId, int areaOfficeId, int ledgerId)
    {
        var b = await _budgetRepository.GetAsync(projectId, areaOfficeId, ledgerId);
        if (b == null) return null;

        return MapToRequest(b);
    }

    public async Task<IEnumerable<BudgetRequest>> GetAllAsync()
    {
        var budgets = await _budgetRepository.GetAllAsync();
        return budgets.Select(MapToRequest);
    }

    public async Task DeleteAsync(int projectId, int areaOfficeId, int ledgerId)
    {
        await _budgetRepository.DeleteAsync(projectId, areaOfficeId, ledgerId);
    }

    private BudgetRequest MapToRequest(Budget b)
    {
        return new BudgetRequest(
            b.ProjectID,
            b.AreaOfficeID,
            b.LedgerID,
            b.Y1Q1Budget, b.Y1Q2Budget, b.Y1Q3Budget, b.Y1Q4Budget,
            b.Y2Q1Budget, b.Y2Q2Budget, b.Y2Q3Budget, b.Y2Q4Budget,
            b.Y3Q1Budget, b.Y3Q2Budget, b.Y3Q3Budget, b.Y3Q4Budget,
            b.Y4Q1Budget, b.Y4Q2Budget, b.Y4Q3Budget, b.Y4Q4Budget,
            b.Y5Q1Budget, b.Y5Q2Budget, b.Y5Q3Budget, b.Y5Q4Budget,
            b.Remarks ?? string.Empty
        );
    }

    private void UpdateBudgetFields(Budget b, BudgetRequest r, string userId)
    {
        b.Y1Q1Budget = r.Y1Q1Budget; b.Y1Q2Budget = r.Y1Q2Budget; b.Y1Q3Budget = r.Y1Q3Budget; b.Y1Q4Budget = r.Y1Q4Budget;
        b.Y2Q1Budget = r.Y2Q1Budget; b.Y2Q2Budget = r.Y2Q2Budget; b.Y2Q3Budget = r.Y2Q3Budget; b.Y2Q4Budget = r.Y2Q4Budget;
        b.Y3Q1Budget = r.Y3Q1Budget; b.Y3Q2Budget = r.Y3Q2Budget; b.Y3Q3Budget = r.Y3Q3Budget; b.Y3Q4Budget = r.Y3Q4Budget;
        b.Y4Q1Budget = r.Y4Q1Budget; b.Y4Q2Budget = r.Y4Q2Budget; b.Y4Q3Budget = r.Y4Q3Budget; b.Y4Q4Budget = r.Y4Q4Budget;
        b.Y5Q1Budget = r.Y5Q1Budget; b.Y5Q2Budget = r.Y5Q2Budget; b.Y5Q3Budget = r.Y5Q3Budget; b.Y5Q4Budget = r.Y5Q4Budget;
        b.Remarks = r.Remarks ?? b.Remarks;
        b.UpdatedBy = userId;
        b.UpdatedDate = DateTime.Now;
    }
}
