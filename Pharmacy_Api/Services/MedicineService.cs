using Microsoft.EntityFrameworkCore;
using Pharmacy.Api.Dtos;
using Pharmacy.Api.Models;
using Pharmacy.Api.Repositories;

namespace Pharmacy.Api.Services;

public class MedicineService
{
    private readonly MedicineRepository _repo;
    public MedicineService(MedicineRepository repo) => _repo = repo;

    public async Task<PagedResult<MedicineDto>> GetPagedAsync(
        int page, int pageSize, string? search, int? categoryId, string? sort)
    {
        var q = _repo.Query();

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(m => m.Name.Contains(search));

        if (categoryId.HasValue)
            q = q.Where(m => m.CategoryId == categoryId.Value);

        q = sort?.ToLower() switch
        {
            "price" => q.OrderBy(m => m.Price),
            "price_desc" => q.OrderByDescending(m => m.Price),
            "stock" => q.OrderBy(m => m.Stock),
            _ => q.OrderBy(m => m.Id)
        };

        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(m => new MedicineDto(m.Id, m.Name, m.Price, m.Stock,
                m.CategoryId, m.Category.Name))
            .ToListAsync();

        return new PagedResult<MedicineDto>(items, total, page, pageSize);
    }

    public async Task<MedicineDto?> GetByIdAsync(int id)
    {
        var m = await _repo.GetById(id);
        return m == null ? null : new MedicineDto(m.Id, m.Name, m.Price, m.Stock, m.CategoryId, m.Category.Name);
    }

    public async Task<MedicineDto> CreateAsync(CreateMedicineDto dto)
    {
        var m = new Medicine
        {
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId
        };
        await _repo.Add(m);
        var saved = await _repo.GetById(m.Id);
        return new MedicineDto(saved!.Id, saved.Name, saved.Price, saved.Stock, saved.CategoryId, saved.Category.Name);
    }

    public async Task<bool> UpdateAsync(int id, UpdateMedicineDto dto)
    {
        var m = await _repo.GetById(id);
        if (m == null) return false;
        m.Name = dto.Name; m.Price = dto.Price; m.Stock = dto.Stock; m.CategoryId = dto.CategoryId;
        await _repo.Update(m);
        return true;
    }

    public Task<bool> DeleteAsync(int id) => _repo.Remove(id);


}