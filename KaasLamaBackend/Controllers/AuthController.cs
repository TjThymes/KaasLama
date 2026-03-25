using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Runtime.CompilerServices;

namespace KaasLamaBackend.Controllers
{
    [ApiController]
    [Route("Auth")]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class AuthController : ControllerBase  
    {
        private readonly IAuthRepo _authRepo;

        public AuthController(IAuthRepo authRepo)
        {
            _authRepo = authRepo;
        }


        [HttpPost("RegisterAccount", Name = "AccountCreationRequest")]
        public async Task<ActionResult> RegisterAccount(RegisterRequestDto request)
        {
            var registerRequest = await _authRepo.RegisterAsync(request);
            if (registerRequest == null)
                return BadRequest("Account Not Registered");

            return Ok(registerRequest);
        }

        [HttpPost("LoginAccount", Name = "AccountLogin")]
        public async Task<ActionResult<LoginRequestDto>>LoginAccount(LoginRequestDto request)
        {
            var logRequest = await _authRepo.LoginAsync(request);
            if (logRequest == null)
                return BadRequest("User Login Failed");

            return Ok(logRequest);
        }

    }
}
