using System.Net.Http.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;

namespace Pharmacy.Client.Services;

public class LoginDto
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}
public record RegisterDto(string FullName, string Email, string Password, string Role);
public record TokenDto(string Token, string Role, string FullName);

public class AuthService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _localStorage;
    private readonly CustomAuthStateProvider _authProvider;

    public AuthService(HttpClient http, ILocalStorageService localStorage, AuthenticationStateProvider authProvider)
    {
        _http = http;
        _localStorage = localStorage;
        _authProvider = (CustomAuthStateProvider)authProvider;
    }

    public async Task<bool> LoginAsync(LoginDto dto)
    {
        // ВАЖНО: здесь URL должен совпадать с API
        var response = await _http.PostAsJsonAsync("auth/login", dto);
        if (!response.IsSuccessStatusCode) return false;

        var token = await response.Content.ReadFromJsonAsync<TokenDto>();
        await _localStorage.SetItemAsync("authToken", token!.Token);
        await _localStorage.SetItemAsync("role", token.Role);
        _authProvider.NotifyUserAuthentication(token.Token);
        return true;
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync("authToken");
        await _localStorage.RemoveItemAsync("role");
        _authProvider.NotifyUserLogout();
    }
}