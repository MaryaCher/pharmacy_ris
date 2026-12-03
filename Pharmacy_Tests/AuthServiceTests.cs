using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Pharmacy.Api.Data;
using Pharmacy.Api.Dtos;
using Pharmacy.Api.Models;
using Pharmacy.Api.Services;
using Xunit;

namespace Pharmacy.Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_ReturnsNull_WhenEmailExists()
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var db = new PharmacyContext(options);
        db.Users.Add(new User { Email = "test@test.ru", FullName = "T", PasswordHash = "x", Role = "Admin" });
        await db.SaveChangesAsync();

        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "SuperSecretKeyForTesting_1234567890_abcdef",
            ["Jwt:Issuer"] = "Test",
            ["Jwt:Audience"] = "Test"
        }).Build();

        var svc = new AuthService(db, config);
        var result = await svc.RegisterAsync(new RegisterDto("T2", "test@test.ru", "123456", "Admin"));

        Assert.Null(result);
    }
}