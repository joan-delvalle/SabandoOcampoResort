using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SabandoOcampoResort.Data;

namespace SabandoOcampoResort.Controllers.Api
{
    [ApiController]
    [Route("api/reports")]
    [Authorize]
    public class ReportsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReportsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("daily")]
        public async Task<IActionResult> Daily([FromQuery] DateTime? date)
        {
            var target = (date ?? DateTime.Today).Date;

            var bookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Include(b => b.Payment)
                .Where(b => b.BookingDate.Date == target ||
                            b.CheckInDate.Date == target ||
                            b.CheckOutDate.Date == target)
                .ToListAsync();

            return Ok(new
            {
                Date = target,
                NewBookings = bookings.Count(b => b.BookingDate.Date == target),
                CheckIns = bookings.Count(b => b.CheckInDate.Date == target && b.Status != "Cancelled"),
                CheckOuts = bookings.Count(b => b.CheckOutDate.Date == target && b.Status != "Cancelled"),
                Revenue = bookings.Where(b => b.Payment?.PaymentDate?.Date == target).Sum(b => b.Payment!.Amount),
                Bookings = bookings
            });
        }

        [HttpGet("monthly")]
        public async Task<IActionResult> Monthly([FromQuery] int? year, [FromQuery] int? month)
        {
            var y = year ?? DateTime.Today.Year;
            var m = month ?? DateTime.Today.Month;
            var start = new DateTime(y, m, 1);
            var end = start.AddMonths(1);

            var bookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Include(b => b.Payment)
                .Where(b => b.BookingDate >= start && b.BookingDate < end)
                .ToListAsync();

            return Ok(new
            {
                Month = start.ToString("MMMM yyyy"),
                TotalBookings = bookings.Count,
                Revenue = bookings.Where(b => b.Payment != null).Sum(b => b.Payment!.Amount),
                Paid = bookings.Count(b => b.Payment?.PaymentStatus == "Paid"),
                Unpaid = bookings.Count(b => b.Payment == null || b.Payment.PaymentStatus == "Unpaid"),
                Cancelled = bookings.Count(b => b.Status == "Cancelled"),
                Bookings = bookings
            });
        }
    }
}
