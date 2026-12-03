using Microsoft.EntityFrameworkCore;
using Pharmacy.Api.Data;
using Pharmacy.Api.Dtos;
using Pharmacy.Api.Models;
using Pharmacy.Api.Repositories;
using Pharmacy.Api.Services;
using Xunit;

namespace Pharmacy.Tests;

public class MedicineServiceTests
{
    private PharmacyContext GetInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new PharmacyContext(options);
        db.Categories.Add(new Category { Name = "Test" });
        db.Medicines.Add(new Medicine { Name = "Aspirin", Price = 100, Stock = 10, CategoryId = 1 });
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsCorrectPageSize()
    {
        var db = GetInMemoryDb();
        var service = new MedicineService(new MedicineRepository(db));

        var result = await service.GetPagedAsync(1, 5, null, null, null);

        Assert.NotNull(result);
        Assert.Equal(1, result.Total);
        Assert.Equal(1, result.Items.Count());
    }

    [Fact]
    public async Task CreateAsync_MapsDtoToEntity()
    {
        var db = GetInMemoryDb();
        var service = new MedicineService(new MedicineRepository(db));

        var dto = new CreateMedicineDto("NewMed", 50, 100, 1);
        var created = await service.CreateAsync(dto);

        Assert.Equal("NewMed", created.Name);
        Assert.Equal(50, created.Price);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenNotFound()
    {
        var db = GetInMemoryDb();
        var service = new MedicineService(new MedicineRepository(db));

        var dto = new UpdateMedicineDto("X", 1, 1, 1);
        var updated = await service.UpdateAsync(999, dto);

        Assert.False(updated);
    }
}