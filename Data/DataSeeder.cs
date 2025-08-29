using CarShopManagmentSystem.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarShopManagmentSystem.Web.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider sp)
        {
            using var scope = sp.CreateScope();
            var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // تطبيق أي Migration جديد
            await db.Database.MigrateAsync();

            // ====== Seeding Roles ======
            string[] roles = { "Admin", "Employee", "Buyer" };
            foreach (var r in roles)
            {
                if (!await roleMgr.RoleExistsAsync(r))
                {
                    await roleMgr.CreateAsync(new IdentityRole(r));
                }
            }

            // ====== Seeding Admin User ======
            var adminEmail = "admin@carshop.com";
            var admin = await userMgr.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                await userMgr.CreateAsync(admin, "Admin#123"); // غيّر الباسورد قبل النشر
                await userMgr.AddToRoleAsync(admin, "Admin");
            }

            // ====== Seeding Manufacturers + SubBrands ======
            if (!db.Manufacturers.Any())
            {
                var manufacturers = new List<Manufacturer>
                {
                    new Manufacturer {
                        Name = "Toyota",
                        LogoPath = "logos/toyota.png",
                        SubBrands = new List<SubBrand>
                        {
                            new SubBrand { Name = "Lexus" },
                            new SubBrand { Name = "Toyota" }
                        }
                    },
                    new Manufacturer {
                        Name = "BMW",
                        LogoPath = "logos/bmw.png",
                        SubBrands = new List<SubBrand>
                        {
                            new SubBrand { Name = "BMW" },
                            new SubBrand { Name = "MINI" },
                            new SubBrand { Name = "Rolls Royce" }
                        }
                    },
                    new Manufacturer {
                        Name = "Honda",
                        LogoPath = "logos/honda.png",
                        SubBrands = new List<SubBrand>
                        {
                            new SubBrand { Name = "Honda" },
                            new SubBrand { Name = "Acura" }
                        }
                    },
                    new Manufacturer {
                        Name = "Hyundai",
                        LogoPath = "logos/hyundai.png",
                        SubBrands = new List<SubBrand>
                        {
                            new SubBrand { Name = "Hyundai" },
                            new SubBrand { Name = "Kia" }
                        }
                    },
                    new Manufacturer {
                        Name = "Ford",
                        LogoPath = "logos/ford.png",
                        SubBrands = new List<SubBrand>
                        {
                            new SubBrand { Name = "Ford" },
                            new SubBrand { Name = "Lincoln" },
                            new SubBrand { Name = "Jaguar" }
                        }
                    },
                    new Manufacturer {
                        Name = "Nissan",
                        LogoPath = "logos/nissan.png",
                        SubBrands = new List<SubBrand>
                        {
                            new SubBrand { Name = "Nissan" },
                            new SubBrand { Name = "Infiniti" },
                            new SubBrand { Name = "Datsun" }
                        }
                    },
                    new Manufacturer {
                        Name = "Geely",
                        LogoPath = "logos/geely.png",
                        SubBrands = new List<SubBrand>
                        {
                            new SubBrand { Name = "Geely" },
                            new SubBrand { Name = "LEVC" },
                            new SubBrand { Name = "Volvo" }
                        }
                    }
                };

                db.Manufacturers.AddRange(manufacturers);
                await db.SaveChangesAsync();
            }
        }
    }
}
