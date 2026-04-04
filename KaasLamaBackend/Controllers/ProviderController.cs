using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using KaasLamaBackend.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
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
                return NotFound(new ApiResponseRegisterDto
                {
                    Success = false,
                    Message = "Provider not found"
                });
            return Ok(new ApiResponseRegisterDto
            {
                Success = true,
                Message = "Provider found",
                DataProvider = request
            });
        }

        [HttpGet("ListProviders", Name = "GetProvidersList")]
        public async Task<ActionResult> GetProvidersList()
        {
            var request = await _providerRepo.GetCareProvidersAsync();
            if (request == null || request.Count < 1)
                return NotFound(new ApiResponseRegisterDto
                { 
                    Success = false,
                    Message = "Providers not found"
                });
            return Ok(new ApiResponseRegisterDto
            {
                Success = true,
                Message = "Providers found",
                ListDataProviders = request
            });
        }

        [HttpPost(Name = "AddProvider")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult> AddProvider(CareProvider provider)
        {
            if (provider == null)
            {
                Console.WriteLine("Request is null.");
                return BadRequest(new ApiResponseRegisterDto{
                    Success = false,
                    Message = "Request is Null" });
            }
            else if (provider.Name == string.Empty)
            {
                Console.WriteLine("Name is empty.");
                return BadRequest(new ApiResponseRegisterDto
                {
                    Success = false,
                    Message = "Name is empty, request invalid"
                });
            }

            var request = await _providerRepo.CreateProviderAsync(provider);
            
            return Ok(new ApiResponseRegisterDto
            {
                Success = true,
                Message = "Provider added",
                DataProvider = request
            });
        }

    }
}
