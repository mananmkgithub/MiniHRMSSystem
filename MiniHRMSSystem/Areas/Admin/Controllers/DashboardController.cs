using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniHRMSSystem.Services.Interfaces.Accounts;

namespace OfficeHub.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.TotalEmployees = 120;
            ViewBag.TotalDepartments = 8;
            ViewBag.PendingLeaves = 3;
            ViewBag.TodayPresent = 97;
            return View();
        }
    }
}
