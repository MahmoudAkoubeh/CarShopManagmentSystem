using CarShopManagmentSystem.Web.Data;
using CarShopManagmentSystem.Web.Models;
using CarShopManagmentSystem.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarShopManagmentSystem.Web.Areas.Employees.Controllers
{
    [Area("Employees")]
    [Authorize(Roles = "Employee")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? selectedManufacturerId, CarStatus? selectedStatus)
        {
            var allCars = _context.Cars
                .Include(c => c.Manufacturer)
                .Include(c => c.Images)
                .ToList();

            var allManufacturers = _context.Manufacturers.ToList();
            var allBookings = _context.Bookings.ToList();
            var allSales = _context.Sales.ToList();

            var filteredCars = allCars.AsQueryable();

            if (selectedManufacturerId.HasValue)
                filteredCars = filteredCars.Where(c => c.ManufacturerId == selectedManufacturerId.Value);

            if (selectedStatus.HasValue)
                filteredCars = filteredCars.Where(c => c.Status == selectedStatus.Value);

            var viewModel = new EmployeeCarsViewModel
            {
                Cars = filteredCars.ToList(),
                Manufacturers = allManufacturers,
                SelectedManufacturerId = selectedManufacturerId,
                SelectedStatus = selectedStatus,
                Bookings = allBookings,
                Sales = allSales
            };

            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Create(int CarId, string BuyerId)
        {
            var booking = new Booking
            {
                CarId = CarId,
                BuyerId = BuyerId,
                CreatedAt = DateTime.Now
            };

            _context.Bookings.Add(booking);

            // عدل حالة السيارة لـ Booked
            var car = await _context.Cars.FindAsync(CarId);
            if (car != null)
                car.Status = CarStatus.Booked;

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = booking.Id });
        }

        public async Task<IActionResult> Details(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Car)
                .Include(b => b.Car.Manufacturer)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return NotFound();

            return View(booking);
        }
    }
}
