namespace CleanProject.Application.DTOs;

public record QuarterData(
    decimal Budget,
    decimal Expense,
    decimal Balance,
    decimal Percentage
);

public record ReportItem(
    string Donor,
    string LedgerCode,
    string Particulars,
    QuarterData Q1,
    QuarterData Q2,
    QuarterData Q3,
    QuarterData Q4,
    QuarterData Total
);

public record ConsolidatedReportResponse(
    string ProjectName,
    string ProjectCode,
    string ProjectArea,
    int Year,
    IEnumerable<ReportItem> Items
);
