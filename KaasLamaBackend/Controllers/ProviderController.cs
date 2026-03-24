using Microsoft.AspNetCore.Mvc;

namespace KaasLamaBackend.Controllers
{
    [ApiController]
    [Route("ProviderController")]
    public class ProviderController : Controller
    {
        [HttpGet("ProviderRequest")]
        public async Task<ActionResult> GetProvider()
        {

            return Ok();
        }
    }
}
