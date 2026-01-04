using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

[Table("tblLogIn")]
public class User : BaseEntity
{
    public string Password { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public int AreaOfficeID { get; set; }

    // Permissions
    public bool HasDashboardAccess { get; set; }
    public bool HasExpenditureAccess { get; set; }
    public bool HasReportAccess { get; set; }
    public bool HasCreateProjectAccess { get; set; }
    public bool HasSettingsAccess { get; set; }
    public bool HasAllEditAccess { get; set; }
}
