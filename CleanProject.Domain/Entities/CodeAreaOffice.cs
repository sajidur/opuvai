using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

public class AreaOffice : BaseEntity
{
    public string AreaOfficeDesc { get; set; } = string.Empty;
    public int DistrictID { get; set; }
    [ForeignKey("DistrictID")]
    public District District { get; set; } = null!;
}
