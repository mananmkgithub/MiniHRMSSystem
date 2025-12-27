using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniHRMSSystem.Services.Interfaces.Accounts;

namespace MiniHRMSSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(RoleManager<IdentityRole> roleManager,IUserService userService)
        {
            _roleManager = roleManager;
            _userService = userService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users=await _userService.GetAllUsersAsync();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Roles=await _roleManager.Roles.Where(x=>x.Name!="Admin").ToListAsync();
            return View();
        }

    }
}
