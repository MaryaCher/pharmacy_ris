using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Api.Models;

[Table("Sales")]
public class Sale
{
    [Key] public int Id { get; set; }

    public int MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int Quantity { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }
    public DateTime SoldAt { get; set; } = DateTime.UtcNow;
}