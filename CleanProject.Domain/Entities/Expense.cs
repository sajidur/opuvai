using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

public class Expense : BaseEntity
{
    public int ProjectID { get; set; }
    [ForeignKey("ProjectID")]
    public Project Project { get; set; } = null!;

    public int AreaOfficeID { get; set; }
    [ForeignKey("AreaOfficeID")]
    public AreaOffice AreaOffice { get; set; } = null!;

    public int LedgerID { get; set; }
    [ForeignKey("LedgerID")]
    public Ledger Ledger { get; set; } = null!;

    public DateTime ExpenseDate { get; set; }
    public string VoucherType { get; set; } = string.Empty;
    public int VoucherNo { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
}
