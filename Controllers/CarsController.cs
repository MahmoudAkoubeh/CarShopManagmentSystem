using CarShopManagmentSystem.Web.Data;
using CarShopManagmentSystem.Web.Models;
using CarShopManagmentSystem.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarShopManagmentSystem.Web.Controllers
{
    public class CarsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CarsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // Gallery
        public IActionResult Gallery()
        {
            var model = new GalleryViewModel
            {
                Manufacturers = _context.Manufacturers.ToList(),
                Cars = _context.Cars
                    .Include(c => c.Manufacturer)
                    .Include(c => c.Images)
                    .ToList()
            };
            return View(model);
        }

        // GET: Cars/Details/5
        public async Task<IActionResult> Details(int? id, string returnUrl = null)
        {
            if (id == null) return NotFound();

            var car = await _context.Cars
                .Include(c => c.Manufacturer)
                .Include(c => c.SubBrand)
                .Include(c => c.CarModel)
                .Include(c => c.Images)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (car == null) return NotFound();

            // إذا لم يمرر returnUrl، خذ الرابط من الـ Referer
            ViewData["ReturnUrl"] = returnUrl ?? Request.Headers["Referer"].ToString();

            return View(car);
        }


        // GET: Cars/Create
        public IActionResult Create()
        {
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturers, "Id", "Name");
            ViewData["SubBrandId"] = new SelectList(Enumerable.Empty<SubBrand>(), "Id", "Name");
            ViewData["CarModelId"] = new SelectList(Enumerable.Empty<CarModel>(), "Id", "Name");
            ViewData["EngineTypes"] = Enum.GetValues(typeof(EngineType)).Cast<EngineType>();
            ViewData["BodyTypes"] = Enum.GetValues(typeof(BodyType)).Cast<BodyType>();
            return View();
        }

        // POST: Cars/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Car car, List<IFormFile> CarImages)
        {
            if (!ModelState.IsValid)
            {
                return View(car);
            }

            _context.Cars.Add(car);
            await _context.SaveChangesAsync();

            if (CarImages != null && CarImages.Any())
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                foreach (var file in CarImages)
                {
                    var uniqueName = $"{Guid.NewGuid()}_{file.FileName}";
                    var filePath = Path.Combine(uploadsFolder, uniqueName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    _context.CarImages.Add(new CarImage
                    {
                        CarId = car.Id,
                        FilePath = "/uploads/" + uniqueName,
                        IsPrimary = false
                    });
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Gallery", "Cars");
        }

        // GET: Cars/Edit/5
        public async Task<IActionResult> Edit(int? id, string returnUrl = null)
        {
            if (id == null) return NotFound();

            var car = await _context.Cars
                .Include(c => c.Images)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (car == null) return NotFound();

            // ملء القوائم المنسدلة حسب البيانات الحالية
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturers, "Id", "Name", car.ManufacturerId);
            ViewData["SubBrandId"] = new SelectList(_context.SubBrands.Where(s => s.ManufacturerId == car.ManufacturerId), "Id", "Name", car.SubBrandId);
            ViewData["CarModelId"] = new SelectList(_context.CarModels.Where(m => m.SubBrandId == car.SubBrandId), "Id", "Name", car.CarModelId);
            ViewData["EngineTypes"] = Enum.GetValues(typeof(EngineType)).Cast<EngineType>();
            ViewData["BodyTypes"] = Enum.GetValues(typeof(BodyType)).Cast<BodyType>();

            // تمرير returnUrl للعرض
            ViewData["ReturnUrl"] = returnUrl ?? Request.Headers["Referer"].ToString();

            return View(car);
        }

        // POST: Cars/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Car model, List<IFormFile> CarImages, string returnUrl = null)
        {
            if (id != model.Id) return NotFound();

            var car = await _context.Cars
                .Include(c => c.Images)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (car == null) return NotFound();

            if (ModelState.IsValid)
            {
                // تحديث بيانات السيارة
                car.ManufacturerId = model.ManufacturerId;
                car.SubBrandId = model.SubBrandId;
                car.CarModelId = model.CarModelId;
                car.Year = model.Year;
                car.IsUsed = model.IsUsed;
                car.Kilometers = model.Kilometers;
                car.PurchaseDate = model.PurchaseDate;
                car.CostPrice = model.CostPrice;
                car.EstimatedPriceMin = model.EstimatedPriceMin;
                car.EstimatedPriceMax = model.EstimatedPriceMax;
                car.SellingPrice = model.SellingPrice;
                car.EngineCapacityCc = model.EngineCapacityCc;
                car.EngineType = model.EngineType;
                car.BodyType = model.BodyType;
                car.Color = model.Color;
                car.HasWarranty = model.HasWarranty;
                car.WarrantyMonths = model.WarrantyMonths;
                car.Description = model.Description;
                car.IsPosted = model.IsPosted;

                // التعامل مع الصور
                if (CarImages != null && CarImages.Count > 0)
                {
                    // حذف الصور القديمة من Db وملفات السيرفر
                    foreach (var oldImg in car.Images)
                    {
                        var oldFilePath = Path.Combine("wwwroot", oldImg.FilePath.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                            System.IO.File.Delete(oldFilePath);
                    }
                    _context.CarImages.RemoveRange(car.Images);

                    // إضافة الصور الجديدة
                    foreach (var file in CarImages)
                    {
                        if (file.Length > 0)
                        {
                            var fileName = Path.GetFileName(file.FileName);
                            var filePath = Path.Combine("wwwroot/uploads", fileName);

                            using (var stream = System.IO.File.Create(filePath))
                            {
                                await file.CopyToAsync(stream);
                            }

                            car.Images.Add(new CarImage { FilePath = "/uploads/" + fileName });
                        }
                    }
                }
                // إذا لم يرفع المستخدم صور جديدة، تبقى الصور القديمة كما هي

                await _context.SaveChangesAsync();
                TempData["Success"] = "Car updated successfully!";

                // الرجوع إلى الصفحة السابقة أو التفاصيل
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Gallery", new { id = car.Id });
            }

            // إعادة ملء القوائم المنسدلة عند فشل التحقق من النموذج
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturers, "Id", "Name", model.ManufacturerId);
            ViewData["SubBrandId"] = new SelectList(_context.SubBrands.Where(s => s.ManufacturerId == model.ManufacturerId), "Id", "Name", model.SubBrandId);
            ViewData["CarModelId"] = new SelectList(_context.CarModels.Where(m => m.SubBrandId == model.SubBrandId), "Id", "Name", model.CarModelId);
            ViewData["EngineTypes"] = Enum.GetValues(typeof(EngineType)).Cast<EngineType>();
            ViewData["BodyTypes"] = Enum.GetValues(typeof(BodyType)).Cast<BodyType>();
            ViewData["ReturnUrl"] = returnUrl;

            return View(model);
        }


        // GET: Cars/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var car = await _context.Cars
                .Include(c => c.Manufacturer)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (car == null) return NotFound();

            return View(car);
        }

        // POST: Cars/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var car = await _context.Cars
                .Include(c => c.Images)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (car != null)
            {
                if (car.Images != null && car.Images.Any())
                {
                    _context.CarImages.RemoveRange(car.Images);
                }

                _context.Cars.Remove(car);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Gallery", "Cars");
        }

        #region JSON Endpoints

        public JsonResult GetManufacturerLogo(int manufacturerId)
        {
            var manufacturer = _context.Manufacturers.FirstOrDefault(m => m.Id == manufacturerId);
            return Json(new { logoPath = manufacturer?.LogoPath ?? "/images/no-logo.png" });
        }

        public JsonResult GetSubBrands(int manufacturerId)
        {
            var subBrands = _context.SubBrands
                .Where(s => s.ManufacturerId == manufacturerId)
                .Select(s => new { s.Id, s.Name })
                .ToList();
            return Json(subBrands);
        }

        public JsonResult GetCarModels(int subBrandId)
        {
            var models = _context.CarModels
                .Where(m => m.SubBrandId == subBrandId)
                .Select(m => new { m.Id, m.Name })
                .ToList();
            return Json(models);
        }
        #endregion
    }
}