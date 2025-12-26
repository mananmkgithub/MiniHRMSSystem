using MiniHRMSSystem.Models;

namespace MiniHRMSSystem.Services.Interfaces.Accounts
{
    public interface IAccountService
    {
        Task<ApplicationUser> LoginAsync(string email, string password, bool rememberMe);
        Task LogoutAsync();
        Task<string> GetUserRoleAsync(ApplicationUser user);
    }
}
