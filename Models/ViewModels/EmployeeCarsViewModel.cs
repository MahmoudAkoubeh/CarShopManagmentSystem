using CarShopManagmentSystem.Web.Models;

namespace CarShopManagmentSystem.Web.Models.ViewModels
{
    public class EmployeeCarsViewModel
    {
        public List<Car> Cars { get; set; } = new();
        public int? SelectedManufacturerId { get; set; }
        public CarStatus? SelectedStatus { get; set; }
        public List<Manufacturer> Manufacturers { get; set; } = new();

        // جديد: لجلب الـ Bookings و Sales لكل سيارة
        public List<Booking> Bookings { get; set; } = new();
        public List<Sale> Sales { get; set; } = new();
    }
}
