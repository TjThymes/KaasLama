using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ObjectEnvironmentPlacer.Objects;

namespace ObjectEnvironmentPlacer.Data
{
    public class ApplicationDbContext : IdentityDbContext<LoginUser> 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }




    }
}
