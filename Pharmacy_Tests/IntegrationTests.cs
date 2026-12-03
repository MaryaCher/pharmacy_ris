using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Pharmacy.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((ctx, cfg) =>
        {
            cfg.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = $"Data Source=test_{Guid.NewGuid()}.db",
                ["Jwt:Key"] = "SuperSecretKeyForTesting_1234567890_abcdef",
                ["Jwt:Issuer"] = "Test",
                ["Jwt:Audience"] = "Test"
            });
        });
    }
}

public class IntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public IntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task RegisterAndCreateMedicine_Returns201()
    {
        var regDto = new { fullName = "Admin Int", email = $"int_{Guid.NewGuid()}@test.ru", password = "123456", role = "Admin" };
        var regResponse = await _client.PostAsJsonAsync("/auth/register", regDto);
        
        // Если регистрация вернула ошибку, выводим её для дебага
        Assert.True(regResponse.IsSuccessStatusCode, await regResponse.Content.ReadAsStringAsync());

        var json = await regResponse.Content.ReadFromJsonAsync<JsonElement>();
        var token = json.GetProperty("token").GetString();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var createDto = new { name = "Int Med", price = 99.5, stock = 5, categoryId = 1 };
        var createResponse = await _client.PostAsJsonAsync("/medicines", createDto);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
    }
}