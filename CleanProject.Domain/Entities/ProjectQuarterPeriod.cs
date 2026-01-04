using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

public class ProjectQuarterPeriod : BaseEntity
{
    public int ProjectID { get; set; }
    [ForeignKey("ProjectID")]
    public Project Project { get; set; } = null!;

    public DateTime? Y1Q1Start { get; set; }
    public DateTime? Y1Q1End { get; set; }
    public DateTime? Y1Q2Start { get; set; }
    public DateTime? Y1Q2End { get; set; }
    public DateTime? Y1Q3Start { get; set; }
    public DateTime? Y1Q3End { get; set; }
    public DateTime? Y1Q4Start { get; set; }
    public DateTime? Y1Q4End { get; set; }

    public DateTime? Y2Q1Start { get; set; }
    public DateTime? Y2Q1End { get; set; }
    public DateTime? Y2Q2Start { get; set; }
    public DateTime? Y2Q2End { get; set; }
    public DateTime? Y2Q3Start { get; set; }
    public DateTime? Y2Q3End { get; set; }
    public DateTime? Y2Q4Start { get; set; }
    public DateTime? Y2Q4End { get; set; }

    public DateTime? Y3Q1Start { get; set; }
    public DateTime? Y3Q1End { get; set; }
    public DateTime? Y3Q2Start { get; set; }
    public DateTime? Y3Q2End { get; set; }
    public DateTime? Y3Q3Start { get; set; }
    public DateTime? Y3Q3End { get; set; }
    public DateTime? Y3Q4Start { get; set; }
    public DateTime? Y3Q4End { get; set; }
}
