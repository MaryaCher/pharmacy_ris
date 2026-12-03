using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Api.Dtos;

public record RegisterDto(
    [Required, MaxLength(100)] string FullName,
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password,
    [Required] string Role); 

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password);

public record TokenDto(string Token, string Role, string FullName);

public record MedicineDto(int Id, string Name, decimal Price, int Stock, int CategoryId, string CategoryName);

public record CreateMedicineDto(
    [Required, MaxLength(150)] string Name,
    [Range(0.01, 1_000_000)] decimal Price,
    [Range(0, int.MaxValue)] int Stock,
    [Range(1, int.MaxValue)] int CategoryId);

public record UpdateMedicineDto(
    [Required, MaxLength(150)] string Name,
    [Range(0.01, 1_000_000)] decimal Price,
    [Range(0, int.MaxValue)] int Stock,
    [Range(1, int.MaxValue)] int CategoryId);

public record CreateSaleDto(
    [Range(1, int.MaxValue)] int MedicineId,
    [Range(1, int.MaxValue)] int Quantity);

public record PagedResult<T>(IEnumerable<T> Items, int Total, int Page, int PageSize);