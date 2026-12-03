using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Pharmacy.Api.Data;
using Pharmacy.Api.Dtos;
using Pharmacy.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Pharmacy.Api.Services;

public class AuthService
{
    private readonly PharmacyContext _db;
    private readonly IConfiguration _cfg;

    public AuthService(PharmacyContext db, IConfiguration cfg) { _db = db; _cfg = cfg; }

    public async Task<TokenDto?> RegisterAsync(RegisterDto dto)
    {
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email)) return null;

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCryptHash(dto.Password),
            Role = dto.Role
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return CreateToken(user);
    }

    public async Task<TokenDto?> LoginAsync(LoginDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null || !BCryptVerify(dto.Password, user.PasswordHash)) return null;
        return CreateToken(user);
    }

    private TokenDto CreateToken(User user)
    {
        var jwtKey = "PharmacySecretKeyForLocalDev_1234567890_ABCDEF";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(ClaimTypes.Name, user.FullName)
        };
        var token = new JwtSecurityToken(
            issuer: _cfg["Jwt:Issuer"],
            audience: _cfg["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(_cfg["Jwt:ExpiresMinutes"]!)),
            signingCredentials: creds);

        return new TokenDto(
            new JwtSecurityTokenHandler().WriteToken(token),
            user.Role,
            user.FullName);
    }

    private static string BCryptHash(string password) =>
        Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(
            Encoding.UTF8.GetBytes(password + "_salt")));

    private static bool BCryptVerify(string password, string hash) =>
        BCryptHash(password) == hash;
}