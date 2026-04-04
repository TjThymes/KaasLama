using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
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
                    return BadRequest(new ApiResponseRegisterDto
                    {
                        Success = false,
                        Message = "Request body is null"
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
                    return BadRequest(new ApiResponseRegisterDto
                    {
                        Success = false,
                        Message = "Account not registered"
                    });
                }

                Console.WriteLine("Account registered successfully.");
                Console.WriteLine("=== CONTROLLER REGISTER DEBUG END ===");

                return Ok(new ApiResponseRegisterDto
                {
                    Success = true,
                    Message = "Account registered successfully.",
                    Data = registerRequest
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

        [HttpDelete("DeleteAccount")]
        public async Task<ActionResult> DeleteAccount(string email)
        {
            var deleteRequest = await _authRepo.DeleteUserAsync(email);
            if (deleteRequest == null)
                return BadRequest("User Deletion Failed");
            return Ok(deleteRequest);
        }

        [HttpPost("LoginAccount", Name = "AccountLogin")]
        public async Task<ActionResult>LoginAccount(LoginRequestDto request)
        {
            if (request == null)
            {
                Console.WriteLine("Request is null.");
                return BadRequest(new ApiResponseRegisterDto
                {
                    Success = false,
                    Message = "Request body is null"
                });
            }
            var logRequest = await _authRepo.LoginAsync(request);
            if (logRequest == null)
                return BadRequest(new ApiResponseRegisterDto
                {
                    Success = false,
                    Message = "User Login Failed"
                });

            return Ok(new ApiResponseRegisterDto
            {
                Success = true,
                Message = "Account logged in successfully.",
                Data = logRequest
            });
        }

    }
}
