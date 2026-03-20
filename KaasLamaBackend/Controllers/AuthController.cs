using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace KaasLamaBackend.Controllers
{
    [ApiController]
    [Route("AuthController")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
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
