using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanProject.Domain.Entities;

public class District : BaseEntity
{
    public string DistrictDesc { get; set; } = string.Empty;
}
