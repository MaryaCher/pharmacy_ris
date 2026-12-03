using System.Net.Http.Headers;
using System.Net.Http.Json;
using Blazored.LocalStorage;

namespace Pharmacy.Client.Services;

public record MedicineDto(int Id, string Name, decimal Price, int Stock, int CategoryId, string CategoryName);
public class CreateMedicineDto
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; } = 1;
}
public record PagedResult(List<MedicineDto> Items, int Total, int Page, int PageSize);

public class MedicineApiService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _localStorage;

    public MedicineApiService(HttpClient http, ILocalStorageService localStorage)
    {
        _http = http;
        _localStorage = localStorage;
    }

    private async Task SetAuthHeader()
    {
        var token = await _localStorage.GetItemAsync<string>("authToken");
        if (!string.IsNullOrWhiteSpace(token))
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<PagedResult?> GetMedicinesAsync(int page = 1, int pageSize = 10)
    {
        await SetAuthHeader();
        return await _http.GetFromJsonAsync<PagedResult>($"medicines?page={page}&pageSize={pageSize}");
    }

    public async Task<bool> CreateAsync(CreateMedicineDto dto)
    {
        await SetAuthHeader();
        var response = await _http.PostAsJsonAsync("medicines", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await SetAuthHeader();
        var response = await _http.DeleteAsync($"medicines/{id}");
        return response.IsSuccessStatusCode;
    }
}