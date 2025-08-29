using System.ComponentModel.DataAnnotations.Schema;

namespace CarShopManagmentSystem.Web.Models
{
    // Manufacturer (Brand)
    public class Manufacturer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string LogoPath { get; set; }
        // Navigation
        public List<SubBrand> SubBrands { get; set; } = new();
    }

    // SubBrand (e.g. Lexus belongs to Toyota)
    public class SubBrand
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        // FK to Manufacturer (brand)
        public int ManufacturerId { get; set; }
        public Manufacturer? Manufacturer { get; set; }

        // Models inside this SubBrand
        public List<CarModel> CarModels { get; set; } = new();
    }

    // Car Model (e.g. Corolla under Toyota, RX under Lexus)
    public class CarModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        // FK to SubBrand
        public int SubBrandId { get; set; }
        public SubBrand? SubBrand { get; set; }
    }

    // ================== Enums ==================
    public enum CarStatus { Available = 0, Booked = 1, Sold = 2 }

    public enum EngineType
    {
        Fuel = 0,
        Hybrid = 1,
        Electric = 2
    }

    public enum BodyType
    {
        Sedan,
        Hatchback,
        SUV,
        Coupe,
        Wagon,
        Pickup,
        Van,
        Other
    }

    public enum BookingStatus { Pending = 0, Expired = 1, ConvertedToSale = 2 }

    // ================== Car ==================
    public class Car
    {
        public int Id { get; set; }

        // Brand
        public int ManufacturerId { get; set; }
        public Manufacturer? Manufacturer { get; set; }

        // SubBrand (like Lexus for Toyota)
        public int? SubBrandId { get; set; }
        public SubBrand? SubBrand { get; set; }

        // Model
        public int? CarModelId { get; set; }
        public CarModel? CarModel { get; set; }

        // Free-text model name
        public string Model { get; set; } = "";

        // Year = Model Year
        public int Year { get; set; }

        public bool IsUsed { get; set; }
        public int? Kilometers { get; set; }
        public DateTime? PurchaseDate { get; set; }

        // Prices
        public decimal? CostPrice { get; set; }
        [NotMapped] // EF مش رح يخزنها بالداتا بيز
        public decimal? EstimatedPrice
        {
            get
            {
                if (EstimatedPriceMin.HasValue && EstimatedPriceMax.HasValue)
                    return (EstimatedPriceMin + EstimatedPriceMax) / 2; // متوسط السعر
                return EstimatedPriceMin ?? EstimatedPriceMax; // إذا واحد موجود
            }
            set
            {
                // لما يدخل المستخدم رقم واحد، نخزنه كـ Min و Max نفس الرقم
                EstimatedPriceMin = value;
                EstimatedPriceMax = value;
            }
        }
        public decimal? EstimatedPriceMin { get; set; }
        public decimal? EstimatedPriceMax { get; set; }
        public decimal? SellingPrice { get; set; }

        // Status
        public CarStatus Status { get; set; } = CarStatus.Available;
        public byte[]? RowVersion { get; set; }

        // Images
        public List<CarImage> Images { get; set; } = new();

        // Details
        public string Description { get; set; } = "";
        public bool IsPosted { get; set; } = false;

        // Extra Fields
        public decimal? EngineCapacityCc { get; set; } // e.g. 1998
        public EngineType? EngineType { get; set; }
        public bool HasWarranty { get; set; } = false;
        public int? WarrantyMonths { get; set; }
        public string Color { get; set; } = "";
        public BodyType? BodyType { get; set; }

    }

    // ================== CarImage ==================
    public class CarImage
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }

        public string FilePath { get; set; } = ""; // e.g. wwwroot/uploads/...
        public bool IsPrimary { get; set; }
    }

    // ================== Booking ==================
    public class Booking
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }

        public string BuyerId { get; set; } = ""; // ApplicationUser.Id
        public DateTime HoldUntilUtc { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    // ================== Sale ==================
    public class Sale
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }

        public string? BuyerId { get; set; }
        public string? EmployeeId { get; set; }

        public decimal? SalePrice { get; set; }
        public decimal? CostPriceSnapshot { get; set; }
        public decimal? Profit { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
