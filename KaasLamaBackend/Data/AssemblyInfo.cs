using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using KaasLamaBackend.Models;
using Microsoft.EntityFrameworkCore;


namespace KaasLamaBackend.Data 
{
    public class ApplicationDbContext : IdentityDbContext<UserInfo> 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<CareProvider> CareProviders { get; set; }
        public DbSet<ChildTreatment> ChildTreatments { get; set; }
        public DbSet<TreatmentProgress> treatmentProgresses { get; set; }
        public DbSet<TreatmentSteps> treatmentSteps { get; set; }


    }
}
