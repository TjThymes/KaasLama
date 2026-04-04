using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace KaasLamaBackend.Controllers
{
    [ApiController]
    [Route("UserInfo")]
    public class UserInfoController : Controller
    {
        private readonly IUserInfo _userInfo ;

        public UserInfoController(IUserInfo userInfo)
        {
            _userInfo = userInfo;
        }

        [HttpGet(Name = "GetUserInfo")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult> GetUserInfo()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var userInfoRequest = await _userInfo.GetUserInfoAsync(userId);
            if (userInfoRequest == null)
                return NotFound(new ApiResponseRegisterDto
                {
                    Success = false,
                    Message = "User id not found"
                });
            return Ok(new ApiResponseRegisterDto
            {
                Success = true,
                Message = "User info returned",
                UserInfoData = userInfoRequest
            });
        }
    }
}

