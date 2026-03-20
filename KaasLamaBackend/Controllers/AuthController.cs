using Microsoft.AspNetCore.Mvc;

namespace KaasLamaBackend.Controllers
{
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpPost("{CreateAccount}" , Name = "AccountCreationRequest")]
        public async Task<ActionResult> CreateAccount()
        {
            return Ok();
        }

        [HttpGet("{LoginAccount}" , Name = "AccountLogin")]
        public async Task<ActionResult> LoginAccount()
        {
            return Ok(); //Return JWT Token
        }

    }
}
