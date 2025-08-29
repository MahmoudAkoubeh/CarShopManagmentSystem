using CarShopManagmentSystem.Web.Data;
using CarShopManagmentSystem.Web.Models.ViewModels;
using CarShopManagmentSystem.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarShopManagmentSystem.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICarService _carService;
        private readonly ApplicationDbContext _context;
        private readonly IManufacturerService _manufacturerService;

        public HomeController(ICarService carService, ApplicationDbContext context, IManufacturerService manufacturerService)
        {
            _carService = carService;
            _context = context;
            _manufacturerService = manufacturerService;
        }

        public async Task<IActionResult> Index()
        {
            var cars = await _context.Cars
                .Include(c => c.Manufacturer)
                .Include(c => c.Images)
                .ToListAsync();

            var homeCars = cars.Where(c => c.IsPosted).ToList();
            var galleryCars = cars.Where(c => !c.IsPosted).ToList();

            var model = new HomeViewModel
            {
                HomeCars = homeCars,
                GalleryCars = galleryCars
            };

            return View(model);
        }



        public IActionResult About() => View();
        public IActionResult Contact() => View();

        public IActionResult Gallery()
        {
            var model = new GalleryViewModel
            {
                Manufacturers = _context.Manufacturers.ToList(),
                Cars = _context.Cars
                    .Include(c => c.Manufacturer)
                    .Include(c => c.Images) // ✅ أضفنا هذا السطر
                    .ToList()
            };

            return View(model);
        }
    }
}

