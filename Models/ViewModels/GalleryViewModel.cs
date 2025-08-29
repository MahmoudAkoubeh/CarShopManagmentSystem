namespace CarShopManagmentSystem.Web.Models.ViewModels
{
    public class GalleryViewModel
    {
        public List<Manufacturer> Manufacturers { get; set; } = new();
        public List<Car> Cars { get; set; } = new();

        public int? SelectedManufacturerId { get; set; }
        public CarStatus? SelectedStatus { get; set; }
    }
}
