namespace CleanProject.Application.DTOs;

public record UserPermissionRequest(
    string UserId,
    string EmployeeName,
    string Designation,
    string Password,
    bool HasDashboardAccess,
    bool HasExpenditureAccess,
    bool HasReportAccess,
    bool HasCreateProjectAccess,
    bool HasSettingsAccess,
    bool HasAllEditAccess
);

public record UserSummaryResponse(
    string UserId,
    string EmployeeName,
    string Designation,
    bool HasDashboardAccess,
    bool HasExpenditureAccess,
    bool HasReportAccess,
    bool HasCreateProjectAccess,
    bool HasSettingsAccess,
    bool HasAllEditAccess
);
