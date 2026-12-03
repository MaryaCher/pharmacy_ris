using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Api.Models;

[Table("Suppliers")]
public class Supplier
{
    [Key] public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = null!;

    [MaxLength(100)]
    public string? Contact { get; set; }

    public ICollection<Supply> Supplies { get; set; } = new List<Supply>();
}