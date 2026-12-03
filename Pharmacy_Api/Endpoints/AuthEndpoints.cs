using Pharmacy.Api.Dtos;
using Pharmacy.Api.Services;

namespace Pharmacy.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("Auth");

        group.MapPost("/register", async (RegisterDto dto, AuthService svc) =>
        {
            var result = await svc.RegisterAsync(dto);
            return result is null
                ? Results.Problem("Email already in use", statusCode: 409)
                : Results.Ok(result);
        });

        group.MapPost("/login", async (LoginDto dto, AuthService svc) =>
        {
            var result = await svc.LoginAsync(dto);
            return result is null
                ? Results.Problem("Invalid credentials", statusCode: 401)
                : Results.Ok(result);
        });
    }
}