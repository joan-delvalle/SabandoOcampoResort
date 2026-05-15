using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SabandoOcampoResort.Data;
using SabandoOcampoResort.Models;

namespace SabandoOcampoResort.Controllers.Api
{
    [ApiController]
    [Route("api/bookings")]
    [Authorize]
    public class BookingsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BookingsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? status, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var query = _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Include(b => b.Payment)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(b => b.Status == status);
            if (from.HasValue) query = query.Where(b => b.CheckInDate >= from.Value);
            if (to.HasValue) query = query.Where(b => b.CheckOutDate <= to.Value);

            return Ok(await query.OrderByDescending(b => b.BookingDate).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var b = await _context.Bookings
                .Include(x => x.Customer)
                .Include(x => x.Room)
                .Include(x => x.Payment)
                .FirstOrDefaultAsync(x => x.BookingID == id);
            return b == null ? NotFound() : Ok(b);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Booking booking)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            bool conflict = await _context.Bookings.AnyAsync(b =>
                b.RoomID == booking.RoomID &&
                b.Status != "Cancelled" &&
                b.CheckInDate < booking.CheckOutDate &&
                b.CheckOutDate > booking.CheckInDate);

            if (conflict)
                return Conflict(new { message = "Room is already booked for the selected dates." });

            booking.BookingDate = DateTime.Now;
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = booking.BookingID }, booking);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Booking booking)
        {
            if (id != booking.BookingID) return BadRequest();

            bool conflict = await _context.Bookings.AnyAsync(b =>
                b.BookingID != id &&
                b.RoomID == booking.RoomID &&
                b.Status != "Cancelled" &&
                b.CheckInDate < booking.CheckOutDate &&
                b.CheckOutDate > booking.CheckInDate);

            if (conflict)
                return Conflict(new { message = "Room is already booked for the selected dates." });

            _context.Update(booking);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("availability")]
        public async Task<IActionResult> CheckAvailability([FromQuery] DateTime checkIn, [FromQuery] DateTime checkOut)
        {
            if (checkOut <= checkIn)
                return BadRequest(new { message = "Check-out must be after check-in." });

            var bookedIds = await _context.Bookings
                .Where(b => b.Status != "Cancelled" &&
                            b.CheckInDate < checkOut &&
                            b.CheckOutDate > checkIn)
                .Select(b => b.RoomID)
                .Distinct()
                .ToListAsync();

            var available = await _context.Rooms
                .Where(r => r.Status != "Maintenance" && !bookedIds.Contains(r.RoomID))
                .OrderBy(r => r.RoomName)
                .ToListAsync();

            return Ok(available);
        }
    }
}
