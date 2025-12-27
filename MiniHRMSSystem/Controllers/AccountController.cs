using Microsoft.AspNetCore.Mvc;
using MiniHRMSSystem.Services.Interfaces.Accounts;
using MiniHRMSSystem.ViewModels.Accounts;

namespace OfficeHub.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user=await _accountService.LoginAsync(model.Email, model.Password, model.RememberMe);
            if(user==null)
            {
                ModelState.AddModelError(string.Empty, "Invalid Login Attempt");
                return View(model);
            }
            string role = await _accountService.GetUserRoleAsync(user);
            if (role == "Admin")
            {
                TempData["Success"] = "Welcome back, " + user.UserName + "!";
                return RedirectToAction("Index", "Dashboard",new {area="Admin"});
            }
            if(role == "HR")
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Hr" });
            }
            return RedirectToAction("Index", "Dashboard", new { area = "Employee" });
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutAsync();
            TempData["Success"] = "You are logged out!";
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
