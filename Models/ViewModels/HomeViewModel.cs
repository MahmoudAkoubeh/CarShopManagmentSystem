using CarShopManagmentSystem.Web.Models;

namespace CarShopManagmentSystem.Web.Models.ViewModels
{
    public class HomeViewModel
    {
        public bool IsAdmin { get; set; } = false;

        public List<Car> HomeCars { get; set; } = new();
        public List<Car> GalleryCars { get; set; } = new();
    }

}
