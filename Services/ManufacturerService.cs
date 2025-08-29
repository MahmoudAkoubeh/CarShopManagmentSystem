using CarShopManagmentSystem.Web.Data;
using CarShopManagmentSystem.Web.Models;
using CarShopManagmentSystem.Web.Services.Interfaces;
namespace CarShopManagmentSystem.Web.Services
{

    public class ManufacturerService : IManufacturerService
    {
        private readonly ApplicationDbContext _context;

        public ManufacturerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Manufacturer> GetAll()
        {
            return _context.Manufacturers.ToList();
        }
    }
}
