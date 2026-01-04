using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

public class ProjectWithArea : BaseEntity
{
    public int ProjectID { get; set; }
    [ForeignKey("ProjectID")]
    public Project Project { get; set; } = null!;

    public int AreaOfficeID { get; set; }
    [ForeignKey("AreaOfficeID")]
    public AreaOffice AreaOffice { get; set; } = null!;
}
