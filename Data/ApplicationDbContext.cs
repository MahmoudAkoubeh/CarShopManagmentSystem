using CarShopManagmentSystem.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarShopManagmentSystem.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
        public DbSet<SubBrand> SubBrands => Set<SubBrand>();
        public DbSet<CarModel> CarModels => Set<CarModel>();
        public DbSet<Car> Cars => Set<Car>();
        public DbSet<CarImage> CarImages => Set<CarImage>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Sale> Sales => Set<Sale>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // Manufacturer
            b.Entity<Manufacturer>().Property(x => x.Name).IsRequired().HasMaxLength(80);

            // Car
            b.Entity<Car>().Property(x => x.Model).IsRequired().HasMaxLength(80);
            b.Entity<Car>().Property(x => x.Status).HasDefaultValue(CarStatus.Available);
            b.Entity<Car>().Property(x => x.RowVersion).IsRowVersion();
            b.Entity<Car>().Property(x => x.CostPrice).HasPrecision(18, 2);
            b.Entity<Car>().Property(x => x.EstimatedPriceMin).HasPrecision(18, 2);
            b.Entity<Car>().Property(x => x.EstimatedPriceMax).HasPrecision(18, 2);
            b.Entity<Car>().Property(x => x.SellingPrice).HasPrecision(18, 2);

            // CarImage
            b.Entity<CarImage>()
                .HasOne(ci => ci.Car)
                .WithMany(c => c.Images)
                .HasForeignKey(ci => ci.CarId);

            // Booking
            b.Entity<Booking>().HasIndex(x => new { x.CarId, x.Status });

            // Sale
            b.Entity<Sale>().HasIndex(x => x.CreatedAt);
            b.Entity<Sale>().Property(x => x.SalePrice).HasPrecision(18, 2);
            b.Entity<Sale>().Property(x => x.CostPriceSnapshot).HasPrecision(18, 2);
            b.Entity<Sale>().Property(x => x.Profit).HasPrecision(18, 2);
        }
    }
}
