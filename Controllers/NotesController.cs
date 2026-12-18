using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.Dtos;
using NotesApi.Models;
using NotesApi.Services;

namespace NotesApi.Controllers;

[ApiController]
[Authorize]
[Route("notes")]
public class NotesController : ControllerBase
{
    private readonly NotesContext _db;

    public NotesController(NotesContext db) => _db = db;

    private int CurrentUserId => int.Parse(User.FindFirst(TokenService.UserIdClaim)!.Value);

    private static NoteDto ToDto(Note n) => new() { Id = n.Id, Content = n.Content };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<NoteDto>>> GetAll()
    {
        var userId = CurrentUserId;
        var notes = await _db.Notes.AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderBy(n => n.Id)
            .ToListAsync();

        return Ok(notes.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<NoteDto>> GetOne(int id)
    {
        var note = await _db.Notes.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id);
        if (note is null) return NotFound();
        if (note.UserId != CurrentUserId) return Forbid();

        return Ok(ToDto(note));
    }

    [HttpPost]
    public async Task<ActionResult<NoteDto>> Create(NoteInputDto input)
    {
        var note = new Note
        {
            Content = input.Content!,
            UserId = CurrentUserId
        };

        _db.Notes.Add(note);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = note.Id }, ToDto(note));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, NoteInputDto input)
    {
        var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == id);
        if (note is null) return NotFound();
        if (note.UserId != CurrentUserId) return Forbid();

        note.Content = input.Content!;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == id);
        if (note is null) return NotFound();
        if (note.UserId != CurrentUserId) return Forbid();

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
