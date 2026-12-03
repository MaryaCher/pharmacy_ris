using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Api.Models;

[Table("Supplies")]
public class Supply
{
    [Key] public int Id { get; set; }

    public int MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public int Quantity { get; set; }
    public DateTime SuppliedAt { get; set; } = DateTime.UtcNow;
}