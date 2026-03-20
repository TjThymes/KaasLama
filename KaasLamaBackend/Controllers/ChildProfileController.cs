using Microsoft.AspNetCore.Mvc;

namespace KaasLamaBackend.Controllers
{
    //[ApiController]
    public class ChildProfileController : ControllerBase
    {
        [HttpPost("{CreateCP}" , Name = "CreateChildProfile")]
        public async Task<ActionResult> CreateProfile()
        {
            return Ok();
        }

        [HttpGet(Name = "GetCP")]
        public async Task<ActionResult> GetProfile()
        {
            return Ok(); 
        }
    }
}
