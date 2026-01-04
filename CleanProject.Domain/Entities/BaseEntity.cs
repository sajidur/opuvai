using System.ComponentModel.DataAnnotations;

namespace CleanProject.Domain.Entities;

public class BaseEntity
{
    [Key]
    public int Id { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string Status { get; set; } = "Active";
    public string Remarks { get; set; } = string.Empty;
}
