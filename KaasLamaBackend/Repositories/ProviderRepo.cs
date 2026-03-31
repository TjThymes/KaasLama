using KaasLamaBackend.Data;
using KaasLamaBackend.Interfaces;
using KaasLamaBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace KaasLamaBackend.Repositories
{
    public class ProviderRepo : IProviderRepo
    {
        private readonly ApplicationDbContext _context;
        public ProviderRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<CareProvider> CreateProviderAsync(CareProvider provider)
        {
            provider.CareProvider_ID = Guid.NewGuid();
            await _context.CareProviders.AddAsync(provider);
            await _context.SaveChangesAsync();
            return provider;
        }

        public async Task<List<CareProvider>> GetCareProvidersAsync()
        {
            return await _context.CareProviders
                .Include(cp => cp.ChildTreatments)
                .ToListAsync();
        }


        public async Task<CareProvider> RequestProviderAsync(Guid provider)
        {
            var providerQ = await _context.CareProviders.SingleOrDefaultAsync(p => p.CareProvider_ID == provider);
            if (providerQ == null)
                return null;

            return providerQ;
        }
        public async Task<CareProvider?> GetCareProviderWithChildTreatmentsAsync(Guid careProviderId)
        {
            return await _context.CareProviders
                .Include(cp => cp.ChildTreatments)
                .ThenInclude(ct => ct.TreatmentSteps)
                .FirstOrDefaultAsync(cp => cp.CareProvider_ID == careProviderId);
        }
    }
}
