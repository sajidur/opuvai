using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

public class Project : BaseEntity
{
    public string ProjectDesc { get; set; } = string.Empty;
    public int DonorID { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int ProjectDurationInMonth { get; set; }
    public string FocalPerson { get; set; } = string.Empty;
}
