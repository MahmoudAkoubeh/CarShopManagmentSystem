using System;
using System.Linq;
using System.Threading.Tasks;
using CarShopManagmentSystem.Web.Areas.Admin.ViewModels;
using CarShopManagmentSystem.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CarShopManagmentSystem.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] 
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // قائمة الموظفين
        public async Task<IActionResult> Index()
        {
            var employees = await _userManager.GetUsersInRoleAsync("Employee");
            return View(employees);
        }

        // إنشاء موظف
        [HttpGet]
        public IActionResult CreateEmployee() => View(new CreateEmployee());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmployee(CreateEmployee vm)
        {
            if (!ModelState.IsValid) return View(vm);

            if (!await _roleManager.RoleExistsAsync("Employee"))
                await _roleManager.CreateAsync(new IdentityRole("Employee"));

            var existing = await _userManager.FindByEmailAsync(vm.Email);
            if (existing != null)
            {
                ModelState.AddModelError(nameof(vm.Email), "This email is already registered.");
                return View(vm);
            }

            var user = new ApplicationUser
            {
                UserName = vm.Email,
                Email = vm.Email,
                EmailConfirmed = true,
                PhoneNumber = vm.PhoneNumber,
                FullName = vm.FullName
            };

            var createResult = await _userManager.CreateAsync(user, vm.Password);
            if (!createResult.Succeeded)
            {
                foreach (var e in createResult.Errors) ModelState.AddModelError("", e.Description);
                return View(vm);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Employee");
            if (!roleResult.Succeeded)
            {
                foreach (var e in roleResult.Errors) ModelState.AddModelError("", e.Description);
                return View(vm);
            }

            TempData["ok"] = "Employee account created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // تعديل موظف
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null) return NotFound();
            if (!await _userManager.IsInRoleAsync(user, "Employee")) return Forbid();

            var vm = new EditEmployee
            {
                Id = user.Id,
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber,
                FullName = user.FullName
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditEmployee vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = await _userManager.FindByIdAsync(vm.Id);
            if (user is null) return NotFound();

            if (!string.Equals(user.Email, vm.Email, StringComparison.OrdinalIgnoreCase))
            {
                var exists = await _userManager.FindByEmailAsync(vm.Email);
                if (exists != null && exists.Id != user.Id)
                {
                    ModelState.AddModelError(nameof(vm.Email), "This email is already in use.");
                    return View(vm);
                }

                var emailRes = await _userManager.SetEmailAsync(user, vm.Email);
                if (!emailRes.Succeeded)
                {
                    foreach (var e in emailRes.Errors) ModelState.AddModelError("", e.Description);
                    return View(vm);
                }

                var userRes = await _userManager.SetUserNameAsync(user, vm.Email);
                if (!userRes.Succeeded)
                {
                    foreach (var e in userRes.Errors) ModelState.AddModelError("", e.Description);
                    return View(vm);
                }
            }

            user.PhoneNumber = vm.PhoneNumber;
            user.FullName = vm.FullName;
            var updateRes = await _userManager.UpdateAsync(user);
            if (!updateRes.Succeeded)
            {
                foreach (var e in updateRes.Errors) ModelState.AddModelError("", e.Description);
                return View(vm);
            }

            TempData["ok"] = "Employee data updated.";
            return RedirectToAction(nameof(Index));
        }

        // إعادة تعيين كلمة المرور
        [HttpGet]
        public async Task<IActionResult> ResetPassword(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null) return NotFound();
            return View(new ResetPassword { Id = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPassword vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = await _userManager.FindByIdAsync(vm.Id);
            if (user is null) return NotFound();

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var res = await _userManager.ResetPasswordAsync(user, token, vm.NewPassword);
            if (!res.Succeeded)
            {
                foreach (var e in res.Errors) ModelState.AddModelError("", e.Description);
                return View(vm);
            }

            TempData["ok"] = "A new password has been set.";
            return RedirectToAction(nameof(Index));
        }

        // حذف موظف
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null) return NotFound();

            // منع حذف نفسك
            var currentId = _userManager.GetUserId(User);
            if (user.Id == currentId)
            {
                TempData["err"] = "You cannot delete your account.";
                return RedirectToAction(nameof(Index));
            }

            var res = await _userManager.DeleteAsync(user);
            if (!res.Succeeded)
            {
                TempData["err"] = string.Join(" | ", res.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Index));
            }

            TempData["ok"] = "The employee has been removed.";
            return RedirectToAction(nameof(Index));
        }
    }
}
