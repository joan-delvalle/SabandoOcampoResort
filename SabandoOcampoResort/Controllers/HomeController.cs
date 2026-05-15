using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SabandoOcampoResort.Data;
using SabandoOcampoResort.ViewModels;

namespace SabandoOcampoResort.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);

            var bookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Include(b => b.Payment)
                .ToListAsync();

            var rooms = await _context.Rooms.ToListAsync();

            var recentBookings = bookings
                .OrderByDescending(b => b.BookingDate)
                .Take(10)
                .Select(b => new RecentBookingItem
                {
                    BookingID = b.BookingID,
                    CustomerName = b.Customer?.FullName ?? "-",
                    RoomName = b.Room?.RoomName ?? "-",
                    CheckInDate = b.CheckInDate,
                    CheckOutDate = b.CheckOutDate,
                    Status = b.Status,
                    PaymentStatus = b.Payment?.PaymentStatus ?? "No Payment"
                }).ToList();

            var monthlyStats = bookings
                .Where(b => b.BookingDate >= DateTime.Today.AddMonths(-6))
                .GroupBy(b => new { b.BookingDate.Year, b.BookingDate.Month })
                .Select(g => new MonthlyStatItem
                {
                    Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                    BookingCount = g.Count(),
                    Revenue = g.Sum(b => b.Payment?.Amount ?? 0)
                })
                .OrderBy(s => s.Month)
                .ToList();

            var vm = new DashboardViewModel
            {
                TotalBookings = bookings.Count,
                AvailableRooms = rooms.Count(r => r.Status == "Available"),
                OccupiedRooms = rooms.Count(r => r.Status == "Occupied"),
                PendingPayments = bookings.Count(b => b.Payment == null || b.Payment.PaymentStatus == "Unpaid"),
                TotalCustomers = await _context.Customers.CountAsync(),
                TodayCheckIns = bookings.Count(b => b.CheckInDate.Date == today && b.Status != "Cancelled"),
                TodayCheckOuts = bookings.Count(b => b.CheckOutDate.Date == today && b.Status != "Cancelled"),
                MonthlyRevenue = bookings
                    .Where(b => b.BookingDate >= startOfMonth && b.Payment != null)
                    .Sum(b => b.Payment!.Amount),
                RecentBookings = recentBookings,
                MonthlyStats = monthlyStats
            };

            return View(vm);
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
