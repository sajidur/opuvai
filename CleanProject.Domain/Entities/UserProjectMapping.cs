using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

public class UserProjectMapping : BaseEntity
{
    public int UserID { get; set; }
    [ForeignKey("UserID")]
    public User User { get; set; } = null!;

    public int ProjectID { get; set; }
    [ForeignKey("ProjectID")]
    public Project Project { get; set; } = null!;

    public int AreaOfficeID { get; set; }
    [ForeignKey("AreaOfficeID")]
    public AreaOffice AreaOffice { get; set; } = null!;
}
