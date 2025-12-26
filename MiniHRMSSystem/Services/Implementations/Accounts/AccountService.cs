using Microsoft.AspNetCore.Identity;
using MiniHRMSSystem.Models;
using MiniHRMSSystem.Services.Interfaces.Accounts;

namespace MiniHRMSSystem.Services.Implementations.Accounts
{
    public class AccountService : IAccountService
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        public AccountService(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }
        public async Task<string> GetUserRoleAsync(ApplicationUser user)
        {
            var roles=await _userManager.GetRolesAsync(user);
            return roles.FirstOrDefault() ?? string.Empty;
        }

        //Login Logic Here
        public async Task<ApplicationUser> LoginAsync(string email, string password, bool rememberMe)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) { 
                return null;
            }
            var result = await _signInManager.PasswordSignInAsync(user,password,rememberMe,false);
            if(result.Succeeded)
            {
                return user;
            }
            return null;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
