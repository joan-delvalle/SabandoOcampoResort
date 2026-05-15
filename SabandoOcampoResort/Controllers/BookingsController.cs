using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SabandoOcampoResort.Data;
using SabandoOcampoResort.Models;
using SabandoOcampoResort.ViewModels;

namespace SabandoOcampoResort.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, string? status, DateTime? from, DateTime? to)
        {
            var query = _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Include(b => b.Payment)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(b => b.Customer!.FullName.Contains(search) ||
                                         b.Room!.RoomName.Contains(search));

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(b => b.Status == status);

            if (from.HasValue)
                query = query.Where(b => b.CheckInDate >= from.Value);

            if (to.HasValue)
                query = query.Where(b => b.CheckOutDate <= to.Value);

            ViewBag.Search = search;
            ViewBag.Status = status;
            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");

            return View(await query.OrderByDescending(b => b.BookingDate).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            var vm = new BookingViewModel
            {
                Customers = new SelectList(await _context.Customers.OrderBy(c => c.FullName).ToListAsync(), "CustomerID", "FullName"),
                Rooms = new SelectList(await _context.Rooms.Where(r => r.Status == "Available").OrderBy(r => r.RoomName).ToListAsync(), "RoomID", "RoomName")
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingViewModel vm)
        {
            if (vm.CheckOutDate <= vm.CheckInDate)
                ModelState.AddModelError("CheckOutDate", "Check-out must be after check-in.");

            if (ModelState.IsValid)
            {
                bool conflict = await HasConflict(vm.RoomID, vm.CheckInDate, vm.CheckOutDate);
                if (conflict)
                {
                    ModelState.AddModelError("", "This room is already booked for the selected dates. Please choose different dates or another room.");
                }
                else
                {
                    var booking = new Booking
                    {
                        CustomerID = vm.CustomerID,
                        RoomID = vm.RoomID,
                        CheckInDate = vm.CheckInDate,
                        CheckOutDate = vm.CheckOutDate,
                        BookingDate = DateTime.Now,
                        Status = vm.Status,
                        Notes = vm.Notes
                    };
                    _context.Bookings.Add(booking);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Booking #{booking.BookingID} created successfully.";
                    return RedirectToAction(nameof(Index));
                }
            }

            vm.Customers = new SelectList(await _context.Customers.OrderBy(c => c.FullName).ToListAsync(), "CustomerID", "FullName", vm.CustomerID);
            vm.Rooms = new SelectList(await _context.Rooms.Where(r => r.Status == "Available").OrderBy(r => r.RoomName).ToListAsync(), "RoomID", "RoomName", vm.RoomID);
            return View(vm);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            var vm = new BookingViewModel
            {
                BookingID = booking.BookingID,
                CustomerID = booking.CustomerID,
                RoomID = booking.RoomID,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                Status = booking.Status,
                Notes = booking.Notes,
                Customers = new SelectList(await _context.Customers.OrderBy(c => c.FullName).ToListAsync(), "CustomerID", "FullName", booking.CustomerID),
                Rooms = new SelectList(await _context.Rooms.OrderBy(r => r.RoomName).ToListAsync(), "RoomID", "RoomName", booking.RoomID)
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookingViewModel vm)
        {
            if (id != vm.BookingID) return NotFound();

            if (vm.CheckOutDate <= vm.CheckInDate)
                ModelState.AddModelError("CheckOutDate", "Check-out must be after check-in.");

            if (ModelState.IsValid)
            {
                bool conflict = await HasConflict(vm.RoomID, vm.CheckInDate, vm.CheckOutDate, id);
                if (conflict)
                {
                    ModelState.AddModelError("", "This room is already booked for the selected dates.");
                }
                else
                {
                    var booking = await _context.Bookings.FindAsync(id);
                    if (booking == null) return NotFound();

                    booking.CustomerID = vm.CustomerID;
                    booking.RoomID = vm.RoomID;
                    booking.CheckInDate = vm.CheckInDate;
                    booking.CheckOutDate = vm.CheckOutDate;
                    booking.Status = vm.Status;
                    booking.Notes = vm.Notes;

                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Booking updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
            }

            vm.Customers = new SelectList(await _context.Customers.OrderBy(c => c.FullName).ToListAsync(), "CustomerID", "FullName", vm.CustomerID);
            vm.Rooms = new SelectList(await _context.Rooms.OrderBy(r => r.RoomName).ToListAsync(), "RoomID", "RoomName", vm.RoomID);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            booking.Status = "Cancelled";
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Booking #{id} has been cancelled.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.BookingID == id);

            if (booking == null) return NotFound();
            return View(booking);
        }

        public async Task<IActionResult> Availability(AvailabilityViewModel vm)
        {
            if (vm.CheckInDate != default && vm.CheckOutDate != default && vm.CheckOutDate > vm.CheckInDate)
            {
                var bookedRoomIds = await _context.Bookings
                    .Where(b => b.Status != "Cancelled" &&
                                b.CheckInDate < vm.CheckOutDate &&
                                b.CheckOutDate > vm.CheckInDate)
                    .Select(b => b.RoomID)
                    .Distinct()
                    .ToListAsync();

                vm.AvailableRooms = await _context.Rooms
                    .Where(r => r.Status != "Maintenance" && !bookedRoomIds.Contains(r.RoomID))
                    .OrderBy(r => r.RoomName)
                    .ToListAsync();

                vm.Searched = true;
            }

            return View(vm);
        }

        private async Task<bool> HasConflict(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null)
        {
            var query = _context.Bookings
                .Where(b => b.RoomID == roomId &&
                            b.Status != "Cancelled" &&
                            b.CheckInDate < checkOut &&
                            b.CheckOutDate > checkIn);

            if (excludeBookingId.HasValue)
                query = query.Where(b => b.BookingID != excludeBookingId.Value);

            return await query.AnyAsync();
        }
    }
}
