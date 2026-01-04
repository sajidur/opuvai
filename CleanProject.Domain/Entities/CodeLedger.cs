using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

public class Ledger : BaseEntity
{
    public string LedgerCodeDesc { get; set; } = string.Empty;
    public int LedgerSubGroupID { get; set; }
    [ForeignKey("LedgerSubGroupID")]
    public LedgerSubGroup LedgerSubGroup { get; set; } = null!;
    public int ProjectID { get; set; }
}
