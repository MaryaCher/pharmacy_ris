using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Api.Models;

[Table("Users")]
public class User
{
    [Key] public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required, MaxLength(100)]
    public string Email { get; set; } = null!;

    [Required]
    public string PasswordHash { get; set; } = null!;

    [Required, MaxLength(20)]
    public string Role { get; set; } = "Pharmacist";

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}