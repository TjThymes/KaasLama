using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using KaasLamaBackend.Models;
using Microsoft.EntityFrameworkCore;


namespace KaasLamaBackend.Data 
{
    public class ApplicationDbContext : IdentityDbContext<UserInfo> 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }




    }
}
