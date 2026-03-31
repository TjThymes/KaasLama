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

    public class AuthController : ControllerBase  
    {
        private readonly IAuthRepo _authRepo;

        public AuthController(IAuthRepo authRepo)
        {
            _authRepo = authRepo;
        }

        [HttpPost("RegisterAccount", Name = "AccountCreationRequest")]
        public async Task<ActionResult> RegisterAccount([FromBody] RegisterRequestDto request)
        {
            try
            {
                Console.WriteLine("=== CONTROLLER REGISTER DEBUG START ===");

                if (request == null)
                {
                    Console.WriteLine("Request is null.");
                    return BadRequest(new
                    {
                        success = false,
                        message = "Request body is null."
                    });
                }

                Console.WriteLine($"Email: {request.Email}");
                Console.WriteLine($"ChildAge: {request.ChildAge}");
                Console.WriteLine($"ChildName: {request.ChildName}");
                Console.WriteLine($"StartDate: {request.StartDate}");
                Console.WriteLine($"AvatarHead: {request.AvatarHead}");
                Console.WriteLine($"AvatarBody: {request.AvatarBody}");
                Console.WriteLine($"CareProviderId: {request.CareProviderId}");
                Console.WriteLine($"ChildTreatmentId: {request.ChildTreatmentId}");

                var registerRequest = await _authRepo.RegisterAsync(request);

                if (registerRequest == null)
                {
                    Console.WriteLine("RegisterAsync returned null.");

                    return BadRequest(new
                    {
                        success = false,
                        message = "Account not registered.",
                        debug = new
                        {
                            email = request.Email,
                            childAge = request.ChildAge,
                            childName = request.ChildName,
                            startDate = request.StartDate,
                            avatarHead = request.AvatarHead,
                            avatarBody = request.AvatarBody,
                            careProviderId = request.CareProviderId,
                            childTreatmentId = request.ChildTreatmentId
                        }
                    });
                }

                Console.WriteLine("Account registered successfully.");
                Console.WriteLine("=== CONTROLLER REGISTER DEBUG END ===");

                return Ok(new
                {
                    success = true,
                    message = "Account registered successfully.",
                    data = registerRequest
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("=== CONTROLLER REGISTER ERROR ===");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"InnerException: {ex.InnerException?.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An exception occurred while registering the account.",
                    error = ex.Message,
                    innerException = ex.InnerException?.Message
                });
            }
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
