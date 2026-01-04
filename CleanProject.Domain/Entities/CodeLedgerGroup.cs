using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

public class LedgerGroup : BaseEntity
{
    public string LedgerGroupDesc { get; set; } = string.Empty;
    public int ProjectID { get; set; }
}
