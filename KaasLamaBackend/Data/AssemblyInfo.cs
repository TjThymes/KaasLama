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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ChildTreatment>()
                .HasOne(ct => ct.CareProvider)
                .WithMany(cp => cp.ChildTreatments)
                .HasForeignKey(ct => ct.CareProvider_ID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TreatmentSteps>()
                .HasOne(ts => ts.ChildTreatment)
                .WithMany(ct => ct.TreatmentSteps)
                .HasForeignKey(ts => ts.ChildTreatment_ID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
