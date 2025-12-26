using Microsoft.AspNetCore.Identity;
using MiniHRMSSystem.Models;
namespace MiniHRMSSystem.Seed
{
    public class RoleSeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            var role = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            string[] roles = { "Admin", "HR", "Employee" };
            foreach (var rol in roles)
            {
                if (!await role.RoleExistsAsync(rol))
                {
                    await role.CreateAsync(new IdentityRole(rol));
                }
            }
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            string adminEmail = "admin@hrms.com";
            string adminPassword = "Admin@123";
            string adminRole = "Admin";
            //  Role Check
            if (!await roleManager.RoleExistsAsync(adminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRole));
            }
            // User Check
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var user = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, adminRole);
                }
            }
        }
    }
}
