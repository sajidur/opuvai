using CleanProject.Application.DTOs;
using CleanProject.Application.Interfaces;
using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;

namespace CleanProject.Application.Services;

public class ReportService : IReportService
{
    private readonly IProjectRepository _projectRepo;
    private readonly IAreaOfficeRepository _areaRepo;
    private readonly IBudgetRepository _budgetRepo;
    private readonly IExpenseRepository _expenseRepo;
    private readonly IProjectQuarterPeriodRepository _periodRepo;
    private readonly ILedgerRepository _ledgerRepo;

    public ReportService(
        IProjectRepository projectRepo,
        IAreaOfficeRepository areaRepo,
        IBudgetRepository budgetRepo,
        IExpenseRepository expenseRepo,
        IProjectQuarterPeriodRepository periodRepo,
        ILedgerRepository ledgerRepo)
    {
        _projectRepo = projectRepo;
        _areaRepo = areaRepo;
        _budgetRepo = budgetRepo;
        _expenseRepo = expenseRepo;
        _periodRepo = periodRepo;
        _ledgerRepo = ledgerRepo;
    }

    public async Task<ConsolidatedReportResponse> GetConsolidatedReportAsync(int projectId, int areaOfficeId, int year)
    {
        var project = await _projectRepo.GetByIdAsync(projectId);
        var area = await _areaRepo.GetByIdAsync(areaOfficeId);
        var periods = await _periodRepo.GetByProjectIdAsync(projectId);
        var ledgers = (await _ledgerRepo.GetAllAsync()) .Where(l => l.ProjectID == projectId || l.ProjectID == 0);

        if (periods == null) throw new Exception("Quarter periods not defined for this project.");
        var quarterRanges = GetQuarterRanges(periods, year);
        var expenseList = await _expenseRepo.GetListAsync(projectId, areaOfficeId, null);
        
        var reportItems = new List<ReportItem>();

        foreach (var ledger in ledgers)
        {
            var budgetRecord = await _budgetRepo.GetAsync(projectId, areaOfficeId, ledger.Id);
            
            var q1 = CalculateQuarterData(budgetRecord != null ? new[] { budgetRecord } : null, expenseList, ledger.Id, year, 1, quarterRanges[0]);
            var q2 = CalculateQuarterData(budgetRecord != null ? new[] { budgetRecord } : null, expenseList, ledger.Id, year, 2, quarterRanges[1]);
            var q3 = CalculateQuarterData(budgetRecord != null ? new[] { budgetRecord } : null, expenseList, ledger.Id, year, 3, quarterRanges[2]);
            var q4 = CalculateQuarterData(budgetRecord != null ? new[] { budgetRecord } : null, expenseList, ledger.Id, year, 4, quarterRanges[3]);

            reportItems.Add(CreateReportItem(ledger, q1, q2, q3, q4));
        }

        return new ConsolidatedReportResponse(project?.ProjectDesc ?? "N/A", projectId.ToString(), area?.AreaOfficeDesc ?? "All Areas", year, reportItems);
    }

    public async Task<ConsolidatedReportResponse> GetProjectConsolidatedReportAsync(int projectId, int year)
    {
        var project = await _projectRepo.GetByIdAsync(projectId);
        var periods = await _periodRepo.GetByProjectIdAsync(projectId);
        var ledgers = (await _ledgerRepo.GetAllAsync()) .Where(l => l.ProjectID == projectId || l.ProjectID == 0);

        if (periods == null) throw new Exception("Quarter periods not defined for this project.");
        var quarterRanges = GetQuarterRanges(periods, year);
        var expenseList = await _expenseRepo.GetProjectListAsync(projectId, null);
        
        var reportItems = new List<ReportItem>();

        foreach (var ledger in ledgers)
        {
            var budgetRecords = await _budgetRepo.GetByProjectAsync(projectId, ledger.Id);
            
            var q1 = CalculateQuarterData(budgetRecords, expenseList, ledger.Id, year, 1, quarterRanges[0]);
            var q2 = CalculateQuarterData(budgetRecords, expenseList, ledger.Id, year, 2, quarterRanges[1]);
            var q3 = CalculateQuarterData(budgetRecords, expenseList, ledger.Id, year, 3, quarterRanges[2]);
            var q4 = CalculateQuarterData(budgetRecords, expenseList, ledger.Id, year, 4, quarterRanges[3]);

            reportItems.Add(CreateReportItem(ledger, q1, q2, q3, q4));
        }

        return new ConsolidatedReportResponse(project?.ProjectDesc ?? "N/A", projectId.ToString(), "Consolidated (All Areas)", year, reportItems);
    }

    private ReportItem CreateReportItem(Ledger ledger, QuarterData q1, QuarterData q2, QuarterData q3, QuarterData q4)
    {
        var totalBudget = q1.Budget + q2.Budget + q3.Budget + q4.Budget;
        var totalExp = q1.Expense + q2.Expense + q3.Expense + q4.Expense;
        var total = new QuarterData(
            totalBudget,
            totalExp,
            totalBudget - totalExp,
            totalBudget > 0 ? (totalExp / totalBudget * 100) : 0
        );

        return new ReportItem(
            "N/A", ledger.Id.ToString(), ledger.LedgerCodeDesc,
            q1, q2, q3, q4, total
        );
    }

    private (DateTime Start, DateTime End)[] GetQuarterRanges(ProjectQuarterPeriod p, int year)
    {
        if (year == 1)
            return new[] { 
                (p.Y1Q1Start ?? DateTime.MinValue, p.Y1Q1End ?? DateTime.MaxValue), 
                (p.Y1Q2Start ?? DateTime.MinValue, p.Y1Q2End ?? DateTime.MaxValue), 
                (p.Y1Q3Start ?? DateTime.MinValue, p.Y1Q3End ?? DateTime.MaxValue), 
                (p.Y1Q4Start ?? DateTime.MinValue, p.Y1Q4End ?? DateTime.MaxValue) 
            };
        if (year == 2)
            return new[] { 
                (p.Y2Q1Start ?? DateTime.MinValue, p.Y2Q1End ?? DateTime.MaxValue), 
                (p.Y2Q2Start ?? DateTime.MinValue, p.Y2Q2End ?? DateTime.MaxValue), 
                (p.Y2Q3Start ?? DateTime.MinValue, p.Y2Q3End ?? DateTime.MaxValue), 
                (p.Y2Q4Start ?? DateTime.MinValue, p.Y2Q4End ?? DateTime.MaxValue) 
            };
        if (year == 3)
            return new[] { 
                (p.Y3Q1Start ?? DateTime.MinValue, p.Y3Q1End ?? DateTime.MaxValue), 
                (p.Y3Q2Start ?? DateTime.MinValue, p.Y3Q2End ?? DateTime.MaxValue), 
                (p.Y3Q3Start ?? DateTime.MinValue, p.Y3Q3End ?? DateTime.MaxValue), 
                (p.Y3Q4Start ?? DateTime.MinValue, p.Y3Q4End ?? DateTime.MaxValue) 
            };
        
        throw new Exception("Only years 1-3 are supported for consolidated report dates.");
    }

    private QuarterData CalculateQuarterData(IEnumerable<Budget>? budgets, IEnumerable<Expense> expenses, int ledgerId, int year, int quarter, (DateTime Start, DateTime End) range)
    {
        decimal budget = 0;
        if (budgets != null)
        {
            foreach (var b in budgets)
            {
                if (year == 1)
                {
                    if (quarter == 1) budget += b.Y1Q1Budget;
                    else if (quarter == 2) budget += b.Y1Q2Budget;
                    else if (quarter == 3) budget += b.Y1Q3Budget;
                    else if (quarter == 4) budget += b.Y1Q4Budget;
                }
                else if (year == 2)
                {
                    if (quarter == 1) budget += b.Y2Q1Budget;
                    else if (quarter == 2) budget += b.Y2Q2Budget;
                    else if (quarter == 3) budget += b.Y2Q3Budget;
                    else if (quarter == 4) budget += b.Y2Q4Budget;
                }
                else if (year == 3)
                {
                    if (quarter == 1) budget += b.Y3Q1Budget;
                    else if (quarter == 2) budget += b.Y3Q2Budget;
                    else if (quarter == 3) budget += b.Y3Q3Budget;
                    else if (quarter == 4) budget += b.Y3Q4Budget;
                }
            }
        }

        decimal exp = expenses
            .Where(e => e.LedgerID == ledgerId && e.ExpenseDate.Date >= range.Start.Date && e.ExpenseDate.Date <= range.End.Date)
            .Sum(e => e.Amount);

        return new QuarterData(
            budget,
            exp,
            budget - exp,
            budget > 0 ? (exp / budget * 100) : 0
        );
    }
}
