using System.ComponentModel.DataAnnotations;
using Pharmacy.Api.Models;
using Xunit;

namespace Pharmacy.Tests;

public class MedicineValidationTests
{
    [Fact]
    public void Medicine_WithEmptyName_FailsValidation()
    {
        var medicine = new Medicine { Name = "", Price = 100, Stock = 1, CategoryId = 1 };
        var context = new ValidationContext(medicine);
        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(medicine, context, results, true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.ErrorMessage != null);
    }
}