using KaasLamaBackend.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KaasLamaBackend.Controllers
{
    [ApiController]
    [Route("UserInfoController")]
    public class UserInfoController : Controller
    {
        private readonly IUserInfo _userInfo ;

        public UserInfoController(IUserInfo userInfo)
        {
            _userInfo = userInfo;
        }

        [HttpGet(Name = "GetUserInfo")]
        public async Task<ActionResult> GetUserInfo(string userId)
        {
            var userInfoRequest = await _userInfo.GetUserInfoAsync(userId);
            if (userInfoRequest == null)
                return NotFound();
            return Ok(userInfoRequest);
        }
    }
}
