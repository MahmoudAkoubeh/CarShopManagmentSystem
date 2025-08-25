using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarShopManagmentSystem.Web.Areas.Employees.Controllers
{
    [Area("Employees")]
    [Authorize(Roles = "Employee")]
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
