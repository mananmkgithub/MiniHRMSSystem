using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniHRMSSystem.Models;
using MiniHRMSSystem.Services.Interfaces.Accounts;

namespace MiniHRMSSystem.Services.Implementations.Accounts
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IdentityResult> AssignRoleAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return await _userManager.AddToRoleAsync(user,roleName);
        }

        public async Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password)
        {
            return await _userManager.CreateAsync(user, password);
        }

        public async Task<List<ApplicationUser>> GetAllUsersAsync()
        {
            return await _userManager.Users.ToListAsync();
        }

        public async Task<ApplicationUser> GetByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task<List<string>> GetUserRolesAsync(string userId)
        {
            var user=await _userManager.FindByIdAsync(userId);
            return (await _userManager.GetRolesAsync(user)).ToList();
        }

        public async Task<IdentityResult> UpdateUserAsync(ApplicationUser user)
        {
            return await _userManager.UpdateAsync(user); 
        }
    }
}
