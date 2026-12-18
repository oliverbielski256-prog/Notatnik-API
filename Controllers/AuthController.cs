using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.Dtos;
using NotesApi.Models;
using NotesApi.Services;

namespace NotesApi.Controllers;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly NotesContext _db;
    private readonly PasswordService _passwords;
    private readonly TokenService _tokens;

    public AuthController(NotesContext db, PasswordService passwords, TokenService tokens)
    {
        _db = db;
        _passwords = passwords;
        _tokens = tokens;
    }

    [HttpPost("/register")]
    public async Task<IActionResult> Register(CredentialsDto input)
    {
        var email = input.Email!.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Conflict(new { message = "Użytkownik o takim adresie email już istnieje." });

        var user = new User
        {
            Email = email,
            PasswordHash = _passwords.Hash(input.Password!)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPost("/login")]
    public async Task<IActionResult> Login(CredentialsDto input)
    {
        var email = input.Email!.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null || !_passwords.Verify(input.Password!, user.PasswordHash))
            return Unauthorized();

        // JsonResult serializuje string jako JSON, czyli token w cudzysłowie ("eyJ..."),
        // tak jak oczekują testy.
        return new JsonResult(_tokens.Create(user));
    }
}
