using CarShopManagmentSystem.Web.Data;
using CarShopManagmentSystem.Web.Models;
using CarShopManagmentSystem.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace CarShopManagmentSystem.Web.Services
{

    public class CarService : ICarService
    {
        private readonly ApplicationDbContext _context;

        public CarService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Car> GetAllCars()
        {
            return _context.Cars
                .Include(c => c.Manufacturer)
                .Include(c => c.Images)
                .ToList();
        }
    }
}
