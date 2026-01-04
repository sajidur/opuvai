using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

public class Donor : BaseEntity
{
    public string DonorDesc { get; set; } = string.Empty;
}
