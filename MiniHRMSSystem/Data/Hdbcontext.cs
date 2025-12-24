using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiniHRMSSystem.Models;

namespace MiniHRMSSystem.Data
{
    public class Hdbcontext:IdentityDbContext<ApplicationUser>
    {
        public Hdbcontext(DbContextOptions<Hdbcontext> options) : base(options) { }

    }
}
