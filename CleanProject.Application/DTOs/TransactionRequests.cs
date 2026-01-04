namespace CleanProject.Application.DTOs;

public record ExpenseRequest(
    int? ExpenseID,
    int ProjectID, int AreaOfficeID, int LedgerID,
    DateTime ExpenseDate, string VoucherType, int VoucherNo, decimal Amount
);

public record ExpenseResponse(
    int ExpenseID,
    DateTime Date,
    int Code,
    string ActivityName,
    string ProjectName,
    string VchType,
    int VchNo,
    decimal Amount,
    string UserId,
    DateTime EntryDate,
    DateTime? UpdateDate
);

public record ProjectWithAreaRequest(int ProjectID, int AreaOfficeID);

public record UserProjectMappingRequest(int UserId, int ProjectID, int AreaOfficeID);
