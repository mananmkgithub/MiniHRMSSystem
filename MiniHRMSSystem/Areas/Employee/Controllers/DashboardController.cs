using Microsoft.AspNetCore.Mvc;

namespace OfficeHub.Areas.Employee.Controllers
{
    [Area("Employee")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
