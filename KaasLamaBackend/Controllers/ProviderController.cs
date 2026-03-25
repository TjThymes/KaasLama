using Microsoft.AspNetCore.Mvc;

namespace KaasLamaBackend.Controllers
{
    [ApiController]
    [Route("Provider")]
    public class ProviderController : Controller
    {
        private readonly ProviderRepo
        [HttpGet("ProviderRequest")]
        public async Task<ActionResult> GetProvider()
        {

            return Ok();
        }
        [HttpPost("AddProvider")]
        public async Task<ActionResult> AddProvider()
        {
            return Ok();
        }
    }
}
