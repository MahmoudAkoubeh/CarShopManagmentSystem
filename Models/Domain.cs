namespace CarShopManagmentSystem.Web.Models
{
    public class Manufacturer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public enum CarStatus { Available = 0, Booked = 1, Sold = 2 }

    public class Car
    {
        public int Id { get; set; }
        public int ManufacturerId { get; set; }
        public Manufacturer? Manufacturer { get; set; }
        public string Model { get; set; } = "";
        public int Year { get; set; }
        public bool IsUsed { get; set; }
        public int? Kilometers { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? CostPrice { get; set; }
        public decimal? AskingPrice { get; set; }
        public decimal? SellingPrice { get; set; }
        public CarStatus Status { get; set; } = CarStatus.Available;
        public byte[]? RowVersion { get; set; }
        public List<CarImage> Images { get; set; } = new();
    }

    public class CarImage
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }
        public string FilePath { get; set; } = ""; // wwwroot/uploads/...
        public bool IsPrimary { get; set; }
    }

    public enum BookingStatus { Pending = 0, Expired = 1, ConvertedToSale = 2 }

    public class Booking
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public string BuyerId { get; set; } = ""; // ApplicationUser.Id
        public DateTime HoldUntilUtc { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class Sale
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public string? BuyerId { get; set; }
        public string? EmployeeId { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? CostPriceSnapshot { get; set; }
        public decimal? Profit { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
