using Pharmacy.Api.Data;
using Pharmacy.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Pharmacy.Api.Repositories;

public class MedicineRepository
{
    private readonly PharmacyContext _db;
    public MedicineRepository(PharmacyContext db) => _db = db;

    public IQueryable<Medicine> Query() =>
        _db.Medicines.AsNoTracking().Include(m => m.Category);

    public Task<Medicine?> GetById(int id) =>
        _db.Medicines.Include(m => m.Category).FirstOrDefaultAsync(m => m.Id == id);

    public Task<List<Category>> GetCategories() =>
        _db.Categories.AsNoTracking().ToListAsync();

    public async Task Add(Medicine m) { _db.Medicines.Add(m); await _db.SaveChangesAsync(); }
    public async Task Update(Medicine m) { _db.Medicines.Update(m); await _db.SaveChangesAsync(); }

    public async Task<bool> Remove(int id)
    {
        var m = await _db.Medicines.FindAsync(id);
        if (m == null) return false;
        _db.Medicines.Remove(m);
        await _db.SaveChangesAsync();
        return true;
    }
}