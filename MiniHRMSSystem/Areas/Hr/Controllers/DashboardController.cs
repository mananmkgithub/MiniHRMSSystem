using Microsoft.AspNetCore.Mvc;

namespace OfficeHub.Areas.Hr.Controllers
{
    [Area("Hr")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
