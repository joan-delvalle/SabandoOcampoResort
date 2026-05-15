using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SabandoOcampoResort.Data;

namespace SabandoOcampoResort.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Daily(DateTime? date)
        {
            var targetDate = date ?? DateTime.Today;

            var bookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Include(b => b.Payment)
                .Where(b => b.BookingDate.Date == targetDate.Date ||
                            b.CheckInDate.Date == targetDate.Date ||
                            b.CheckOutDate.Date == targetDate.Date)
                .OrderBy(b => b.BookingDate)
                .ToListAsync();

            ViewBag.Date = targetDate;
            ViewBag.TotalRevenue = bookings
                .Where(b => b.Payment != null && b.Payment.PaymentDate?.Date == targetDate.Date)
                .Sum(b => b.Payment!.Amount);
            ViewBag.NewBookings = bookings.Count(b => b.BookingDate.Date == targetDate.Date);
            ViewBag.CheckIns = bookings.Count(b => b.CheckInDate.Date == targetDate.Date && b.Status != "Cancelled");
            ViewBag.CheckOuts = bookings.Count(b => b.CheckOutDate.Date == targetDate.Date && b.Status != "Cancelled");

            return View(bookings);
        }

        public async Task<IActionResult> Monthly(int? year, int? month)
        {
            var targetYear = year ?? DateTime.Today.Year;
            var targetMonth = month ?? DateTime.Today.Month;
            var startDate = new DateTime(targetYear, targetMonth, 1);
            var endDate = startDate.AddMonths(1);

            var bookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Include(b => b.Payment)
                .Where(b => b.BookingDate >= startDate && b.BookingDate < endDate)
                .OrderBy(b => b.BookingDate)
                .ToListAsync();

            ViewBag.Year = targetYear;
            ViewBag.Month = targetMonth;
            ViewBag.MonthName = startDate.ToString("MMMM yyyy");
            ViewBag.TotalBookings = bookings.Count;
            ViewBag.TotalRevenue = bookings.Where(b => b.Payment != null).Sum(b => b.Payment!.Amount);
            ViewBag.PaidBookings = bookings.Count(b => b.Payment?.PaymentStatus == "Paid");
            ViewBag.UnpaidBookings = bookings.Count(b => b.Payment == null || b.Payment.PaymentStatus == "Unpaid");
            ViewBag.CancelledBookings = bookings.Count(b => b.Status == "Cancelled");

            var roomStats = bookings
                .GroupBy(b => b.Room?.RoomName ?? "Unknown")
                .Select(g => new { Room = g.Key, Count = g.Count(), Revenue = g.Sum(b => b.Payment?.Amount ?? 0) })
                .OrderByDescending(x => x.Count)
                .ToList();

            ViewBag.RoomStats = roomStats;

            return View(bookings);
        }
    }
}
