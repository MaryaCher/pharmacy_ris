using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Api.Dtos;
using Pharmacy.Api.Services;


namespace Pharmacy.Api.Endpoints;

public static class MedicineEndpoints
{
    public static void MapMedicineEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/medicines")
            .WithTags("Medicines")
            .RequireAuthorization();

        group.MapGet("/", async (
            int page = 1, int pageSize = 10, string? search = null,
            int? categoryId = null, string? sort = null, MedicineService svc = default!) =>
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;
            return Results.Ok(await svc.GetPagedAsync(page, pageSize, search, categoryId, sort));
        });

        group.MapGet("/{id:int}", async (int id, MedicineService svc) =>
        {
            var m = await svc.GetByIdAsync(id);
            return m is null ? Results.NotFound() : Results.Ok(m);
        });

        group.MapPost("/", async (CreateMedicineDto dto, MedicineService svc) =>
            Results.Created($"/medicines", await svc.CreateAsync(dto)))
            .RequireAuthorization(p => p.RequireRole("Admin"));

        group.MapPut("/{id:int}", async (int id, UpdateMedicineDto dto, MedicineService svc) =>
            await svc.UpdateAsync(id, dto) ? Results.NoContent() : Results.NotFound())
            .RequireAuthorization(p => p.RequireRole("Admin"));

        group.MapDelete("/{id:int}", async (int id, MedicineService svc) =>
            await svc.DeleteAsync(id) ? Results.NoContent() : Results.NotFound())
            .RequireAuthorization(p => p.RequireRole("Admin"));

        //прямой запрос
        group.MapGet("/raw-top", async (HttpContext ctx, int top = 5) =>
        {
            var db = ctx.RequestServices.GetRequiredService<Pharmacy.Api.Data.PharmacyContext>();
            var conn = db.Database.GetDbConnection();
            await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, Price, Stock, CategoryId FROM Medicines ORDER BY Price DESC LIMIT @p";
            var p = cmd.CreateParameter();
            p.ParameterName = "@p"; p.Value = top;
            cmd.Parameters.Add(p);

            var result = new List<object>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2),
                    Stock = reader.GetInt32(3),
                    CategoryId = reader.GetInt32(4)
                });
            }
            return Results.Ok(result);
        });
    }
}