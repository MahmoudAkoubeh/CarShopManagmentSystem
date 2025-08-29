using CarShopManagmentSystem.Web.Data;
using CarShopManagmentSystem.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CarShopManagmentSystem.Web.Controllers
{
    [Area("Employees")]
    [Authorize(Roles = "Employee")]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Area("Employees")]
        [Authorize(Roles = "Employee")]
        // GET: Bookings
        public async Task<IActionResult> Index()
        {
            return View(await _context.Bookings.ToListAsync());
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(m => m.Id == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }
        [Area("Employees")]
        [Authorize(Roles = "Employee")]
        // GET: Bookings/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Bookings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CarId,BuyerId,HoldUntilUtc,Status,CreatedAt")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                _context.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(booking);
        }
        [Area("Employees")]
        [Authorize(Roles = "Employee")]
        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Car)
                    .ThenInclude(c => c.Manufacturer)
                .Include(b => b.Car)
                    .ThenInclude(c => c.Images)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return NotFound();

            return View(booking);
        }
        [Area("Employees")]
        [Authorize(Roles = "Employee")]
        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                // تحميل بيانات السيارة فقط لعرضها في الـ View
                booking.Car = await _context.Cars
                    .Include(c => c.Manufacturer)
                    .Include(c => c.Images)
                    .FirstOrDefaultAsync(c => c.Id == booking.CarId);

                // لا حاجة لتحميل Buyer لأننا نتعامل فقط مع BuyerId

                return View(booking);
            }


            try
            {
                _context.Update(booking);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Bookings.Any(b => b.Id == booking.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Details), new { id = booking.Id });
        }

        [Area("Employees")]
        [Authorize(Roles = "Employee")]
        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(m => m.Id == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }
        [Area("Employees")]
        [Authorize(Roles = "Employee")]
        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                // استعادة حالة السيارة المرتبطة
                var car = await _context.Cars.FindAsync(booking.CarId);
                if (car != null)
                {
                    car.Status = CarStatus.Available; // يرجع "Buy" في الجالري
                }

                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Booking deleted. Car is now available again!";
            }
            else
            {
                TempData["Error"] = "Booking not found!";
            }

            return RedirectToAction("Gallery", "Home");
        }
        [Area("Employees")]
        [Authorize(Roles = "Employee")]
        // دالة للتحقق من وجود الحجز
        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.Id == id);
        }
        [Area("Employees")]
        [Authorize(Roles = "Employee")]

        // POST: Bookings/BookCar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookCar(int carId)
        {
            var car = await _context.Cars.FindAsync(carId);
            if (car == null || car.Status != CarStatus.Available)
            {
                TempData["Error"] = "This car is not available for booking.";
                return RedirectToAction("Gallery", "Home");
            }

            // تحديث حالة السيارة
            car.Status = CarStatus.Booked;

            // إنشاء حجز جديد
            var booking = new Booking
            {
                CarId = carId,
                BuyerId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                HoldUntilUtc = DateTime.UtcNow.AddDays(3), // مدة الحجز
                Status = BookingStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Car successfully booked!";
            return RedirectToAction("Index", "Home");
        }
    }
}
