using Microsoft.EntityFrameworkCore;

namespace MiniHRMSSystem.Data
{
    public class Hdbcontext:DbContext
    {
        public Hdbcontext(DbContextOptions<Hdbcontext> options) : base(options) { }

    }
}
