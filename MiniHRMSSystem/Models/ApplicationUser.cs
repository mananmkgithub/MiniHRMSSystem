using Microsoft.AspNetCore.Identity;
using MiniHRMSSystem.Models.Employees;

namespace MiniHRMSSystem.Models
{
    public class ApplicationUser:IdentityUser
    {
        public ICollection<Employee> Employees { get; set; }
    }
}
