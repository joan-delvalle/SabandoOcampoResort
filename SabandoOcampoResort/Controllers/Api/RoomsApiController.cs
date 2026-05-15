using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SabandoOcampoResort.Data;
using SabandoOcampoResort.Models;

namespace SabandoOcampoResort.Controllers.Api
{
    [ApiController]
    [Route("api/rooms")]
    [Authorize]
    public class RoomsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RoomsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? status)
        {
            var query = _context.Rooms.AsQueryable();
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(r => r.Status == status);
            return Ok(await query.OrderBy(r => r.RoomName).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var r = await _context.Rooms.FindAsync(id);
            return r == null ? NotFound() : Ok(r);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] Room room)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = room.RoomID }, room);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Room room)
        {
            if (id != room.RoomID) return BadRequest();
            _context.Update(room);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
