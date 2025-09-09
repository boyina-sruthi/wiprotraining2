using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SecureNoteApi.Models;
using SecureNoteApi.Data;
using System.Security.Claims;

namespace SecureNoteApi.Controllers
{
    [ApiController]
    [Route("api/notes")]
    [Authorize]s
    public class NotesController : ControllerBase 
    {
        private readonly AppDbContext _context;
        public NotesController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        [HttpPost]
        public IActionResult AddNote([FromBody] NoteDto noteDto)
        {
            var note = new Note
            {
                Title = noteDto.Title,
                Content = noteDto.Content,
                UserId = GetUserId()
            };

            _context.Notes.Add(note);
            _context.SaveChanges();

            return Ok(new { message = "Note added successfully.", noteId = note.Id });
        }

        [HttpGet]
        public IActionResult GetNotes()
        {
            var userId = GetUserId();
            var notes = _context.Notes.Where(n => n.UserId == userId).ToList();
            return Ok(notes);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateNote(int id, [FromBody] NoteDto updatedNote)
        {
            var userId = GetUserId();
            var note = _context.Notes.FirstOrDefault(n => n.Id == id && n.UserId == userId);

            if (note == null) return NotFound();

            note.Title = updatedNote.Title;
            note.Content = updatedNote.Content;
            _context.SaveChanges();

            return Ok(new { message = "Note updated successfully." });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteNote(int id)
        {
            var userId = GetUserId();
            var note = _context.Notes.FirstOrDefault(n => n.Id == id && n.UserId == userId);

            if (note == null) return NotFound();

            _context.Notes.Remove(note);
            _context.SaveChanges();

            return Ok(new { message = "Note deleted successfully." });
        }
    }
}
