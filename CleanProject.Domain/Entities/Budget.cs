using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

public class Budget : BaseEntity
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

    [Column(TypeName = "decimal(18,2)")] public decimal Y1Q1Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y1Q2Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y1Q3Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y1Q4Budget { get; set; }

    [Column(TypeName = "decimal(18,2)")] public decimal Y2Q1Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y2Q2Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y2Q3Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y2Q4Budget { get; set; }

    [Column(TypeName = "decimal(18,2)")] public decimal Y3Q1Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y3Q2Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y3Q3Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y3Q4Budget { get; set; }

    [Column(TypeName = "decimal(18,2)")] public decimal Y4Q1Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y4Q2Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y4Q3Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y4Q4Budget { get; set; }

    [Column(TypeName = "decimal(18,2)")] public decimal Y5Q1Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y5Q2Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y5Q3Budget { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Y5Q4Budget { get; set; }
}
