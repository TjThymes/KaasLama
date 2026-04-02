using KaasLamaBackend.Models;

namespace KaasLamaBackend.Interfaces
{
    public interface IProviderRepo
    {
        public Task<CareProvider> CreateProviderAsync(CareProvider provider);
        public Task<CareProvider> RequestProviderAsync(Guid provider);
        public Task<List<CareProvider>> GetCareProvidersAsync();
        Task<CareProvider?> GetCareProviderWithChildTreatmentsAsync(Guid careProviderId);
    }
}
