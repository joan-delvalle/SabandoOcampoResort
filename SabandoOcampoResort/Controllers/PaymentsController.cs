using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SabandoOcampoResort.Data;
using SabandoOcampoResort.Models;

namespace SabandoOcampoResort.Controllers
{
    [Authorize]
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? status)
        {
            var query = _context.Payments
                .Include(p => p.Booking)
                    .ThenInclude(b => b!.Customer)
                .Include(p => p.Booking)
                    .ThenInclude(b => b!.Room)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(p => p.PaymentStatus == status);

            ViewBag.Status = status;
            return View(await query.OrderByDescending(p => p.PaymentDate ?? DateTime.MinValue).ToListAsync());
        }

        public async Task<IActionResult> Create(int? bookingId)
        {
            var unpaidBookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Where(b => b.Status != "Cancelled" && b.Payment == null)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            var payment = new Payment
            {
                PaymentDate = DateTime.Today,
                PaymentStatus = "Paid"
            };

            if (bookingId.HasValue)
            {
                payment.BookingID = bookingId.Value;
                var booking = await _context.Bookings
                    .Include(b => b.Room)
                    .FirstOrDefaultAsync(b => b.BookingID == bookingId.Value);
                if (booking != null)
                    payment.Amount = booking.Room!.Price * booking.Nights;
            }

            ViewBag.Bookings = new SelectList(
                unpaidBookings.Select(b => new {
                    b.BookingID,
                    Label = $"#{b.BookingID} - {b.Customer?.FullName} | {b.Room?.RoomName} ({b.CheckInDate:MM/dd} - {b.CheckOutDate:MM/dd})"
                }),
                "BookingID", "Label", payment.BookingID);

            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Payment payment)
        {
            var existingPayment = await _context.Payments.FirstOrDefaultAsync(p => p.BookingID == payment.BookingID);
            if (existingPayment != null)
            {
                ModelState.AddModelError("BookingID", "A payment record already exists for this booking.");
            }

            if (ModelState.IsValid)
            {
                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Payment recorded successfully.";
                return RedirectToAction(nameof(Index));
            }

            var unpaidBookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Where(b => b.Status != "Cancelled" && b.Payment == null)
                .ToListAsync();

            ViewBag.Bookings = new SelectList(
                unpaidBookings.Select(b => new {
                    b.BookingID,
                    Label = $"#{b.BookingID} - {b.Customer?.FullName} | {b.Room?.RoomName}"
                }),
                "BookingID", "Label", payment.BookingID);

            return View(payment);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Booking)
                    .ThenInclude(b => b!.Customer)
                .Include(p => p.Booking)
                    .ThenInclude(b => b!.Room)
                .FirstOrDefaultAsync(p => p.PaymentID == id);

            if (payment == null) return NotFound();
            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Payment payment)
        {
            if (id != payment.PaymentID) return NotFound();

            if (ModelState.IsValid)
            {
                var existing = await _context.Payments.FindAsync(id);
                if (existing == null) return NotFound();

                existing.Amount = payment.Amount;
                existing.PaymentStatus = payment.PaymentStatus;
                existing.PaymentDate = payment.PaymentDate;
                existing.PaymentMethod = payment.PaymentMethod;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Payment updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            payment = (await _context.Payments
                .Include(p => p.Booking)
                    .ThenInclude(b => b!.Customer)
                .Include(p => p.Booking)
                    .ThenInclude(b => b!.Room)
                .FirstOrDefaultAsync(p => p.PaymentID == id))!;

            return View(payment);
        }
    }
}
