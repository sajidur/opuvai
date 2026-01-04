using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

public class LedgerSubGroup : BaseEntity
{
    public string LedgerSubGroupDesc { get; set; } = string.Empty;
    public int LedgerGroupID { get; set; }
    [ForeignKey("LedgerGroupID")]
    public LedgerGroup LedgerGroup { get; set; } = null!;
    public int ProjectID { get; set; }
}
