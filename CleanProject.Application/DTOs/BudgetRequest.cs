namespace CleanProject.Application.DTOs;

public record BudgetRequest(
    int ProjectID,
    int AreaOfficeID,
    int LedgerID,
    decimal Y1Q1Budget, decimal Y1Q2Budget, decimal Y1Q3Budget, decimal Y1Q4Budget,
    decimal Y2Q1Budget, decimal Y2Q2Budget, decimal Y2Q3Budget, decimal Y2Q4Budget,
    decimal Y3Q1Budget, decimal Y3Q2Budget, decimal Y3Q3Budget, decimal Y3Q4Budget,
    decimal Y4Q1Budget, decimal Y4Q2Budget, decimal Y4Q3Budget, decimal Y4Q4Budget,
    decimal Y5Q1Budget, decimal Y5Q2Budget, decimal Y5Q3Budget, decimal Y5Q4Budget,
    string? Remarks = null
);
