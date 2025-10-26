using JWTAuthentication.Data;
using JWTAuthentication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthentication.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class NotesController : ControllerBase
    {
        private readonly AppDbContext dbcontext;

        public NotesController(AppDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        [HttpGet("get-notes")]
        public async Task<ActionResult<IEnumerable<Note>>> GetAllNotes()
        {
          var notes = await dbcontext.Notes.ToListAsync();
            if (notes != null && notes.Count >0)
            {
                return Ok(notes);
            }
            return NotFound("No notes found");
        }

        [HttpPost("create-note")]
        public async Task<ActionResult> CreateNote(Note note)
        {
            note.Id = Guid.NewGuid();
            await dbcontext.Notes.AddAsync(note);
            await dbcontext.SaveChangesAsync();
            return Ok(note);    
        }

        [HttpPut("update-note/{id}")]
        public async Task<ActionResult> UpdateNoteById([FromRoute] Guid id, [FromBody] Note newNote)
        {
            var existingNote = await dbcontext.Notes.FirstOrDefaultAsync(x => x.Id == id);
            if (existingNote != null)
            {
                existingNote.Description = newNote.Description;
                existingNote.Title = newNote.Title;
                existingNote.IsVisible = newNote.IsVisible;
                await dbcontext.SaveChangesAsync();
                return Ok(existingNote);
            }
            return NotFound();
        }
    }
}
