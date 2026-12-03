using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Api.Models;

[Table("Medicines")]
public class Medicine
{
    [Key] public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    public int Stock { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<Supply> Supplies { get; set; } = new List<Supply>();
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}