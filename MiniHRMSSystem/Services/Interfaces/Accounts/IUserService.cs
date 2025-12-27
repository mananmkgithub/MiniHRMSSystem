using Microsoft.AspNetCore.Identity;
using MiniHRMSSystem.Models;

namespace MiniHRMSSystem.Services.Interfaces.Accounts
{
    public interface IUserService
    {
        Task<List<ApplicationUser>> GetAllUsersAsync();
        Task<ApplicationUser> GetByIdAsync(string id);
        Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password);
        Task<IdentityResult> AssignRoleAsync(string userId, string roleName);
        Task<List<string>> GetUserRolesAsync(string userId);
        Task<IdentityResult> UpdateUserAsync(ApplicationUser user);
    }
}
