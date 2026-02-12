using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportTicketingSystem.Data;
using SupportTicketingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupportTicketingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketCommentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TicketCommentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/TicketComment
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TicketComment>>> GetComments()
        {
            return await _context.TicketComments
                .Include(c => c.Ticket)
                .Include(c => c.User)
                .ToListAsync();
        }

        // GET: api/TicketComment/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TicketComment>> GetComment(Guid id)
        {
            var comment = await _context.TicketComments
                .Include(c => c.Ticket)
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                return NotFound();

            return comment;
        }

        // POST: api/TicketComment
        [HttpPost]
        public async Task<ActionResult<TicketComment>> CreateComment(TicketComment comment)
        {
            comment.Id = Guid.NewGuid();
            comment.CreatedAt = DateTime.UtcNow;

            _context.TicketComments.Add(comment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetComment), new { id = comment.Id }, comment);
        }

        // PUT: api/TicketComment/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComment(Guid id, TicketComment comment)
        {
            if (id != comment.Id)
                return BadRequest();

            _context.Entry(comment).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CommentExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/TicketComment/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(Guid id)
        {
            var comment = await _context.TicketComments.FindAsync(id);
            if (comment == null)
                return NotFound();

            _context.TicketComments.Remove(comment);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CommentExists(Guid id)
        {
            return _context.TicketComments.Any(e => e.Id == id);
        }
    }
}