using KaasLamaBackend.Models;

namespace KaasLamaBackend.Interfaces
{
    public interface IProviderRepo
    {
        public Task<CareProvider> CreateProviderAsync(CareProvider provider);
        public Task<CareProvider> RequestProviderAsync(CareProvider provider);
    }
}
