using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using NotesApi.Models;

namespace NotesApi.Services;

public class TokenService
{
    public const string UserIdClaim = "uid";

    private readonly IConfiguration _config;

    public TokenService(IConfiguration config) => _config = config;

    public string Create(User user)
    {
        var section = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(section["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: section["Issuer"],
            audience: section["Audience"],
            claims: new[]
            {
                new Claim(UserIdClaim, user.Id.ToString()),
                new Claim("email", user.Email)
            },
            expires: DateTime.UtcNow.AddMinutes(int.Parse(section["ExpiresMinutes"] ?? "120")),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
