using KaasLamaBackend.Interfaces;
using KaasLamaBackend.Models;
using Microsoft.AspNetCore.Mvc;

namespace KaasLamaBackend.Controllers
{
    [ApiController]
    [Route("Provider")]
    public class ProviderController : Controller
    {
        private readonly IProviderRepo _providerRepo;
        public ProviderController(IProviderRepo providerRepo)
        {
            _providerRepo = providerRepo;
        }

        [HttpGet("{providerId}", Name = "ProviderRequestByID")]
        public async Task<ActionResult> GetProvider(Guid providerId)
        {
            var request = await _providerRepo.RequestProviderAsync(providerId);
            if (request == null)
                return NotFound();
            return Ok(request);
        }

        [HttpGet("ListProviders", Name = "GetProvidersList")]
        public async Task<ActionResult> GetProvidersList()
        {
            var request = await _providerRepo.GetCareProvidersAsync();
            if (request == null)
                return NotFound();
            return Ok(request);
        }

        [HttpPost(Name = "AddProvider")]
        public async Task<ActionResult> AddProvider(CareProvider provider)
        {
            var request = await _providerRepo.CreateProviderAsync(provider);
            return Ok();
        }

        [HttpGet("{careProviderId}/withtreatments", Name = "GetCareProviderWithTreatments")]
        public async Task<ActionResult<CareProvider>> GetCareProviderWithChildTreatments(Guid careProviderId)
        {
            var provider = await _providerRepo.GetCareProviderWithChildTreatmentsAsync(careProviderId);

            if (provider == null)
                return NotFound();

            return Ok(provider);
        }
    }
}
