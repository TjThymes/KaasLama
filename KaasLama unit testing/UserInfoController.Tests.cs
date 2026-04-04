using KaasLamaBackend.Controllers;
using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.IdentityFramework;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace KaasLama_unit_testing
{
    public class UserInfoControllerTests
    {
        private Mock<IUserInfo> _userInfoRepoMock;
        private UserInfoController _controller;

        public UserInfoControllerTests()
        {
            _userInfoRepoMock = new Mock<IUserInfo>();
            _controller = new UserInfoController(_userInfoRepoMock.Object);
        }

        [Fact]
        public async Task GetUserInfo_Ok_HavingValidIDinToken()
        {
            var fakeRepoReturn = new UserInfoDto
            {
                UserId = "ValidID",
                Email = "JohnPork@gmail.com",
                Age = 7,
                AvatarHead = 1,
                AvatarBody = 2,
                TreatmentDate = new DateOnly(),
                CareProviderId = Guid.NewGuid()
            };
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "ValidID")
            };

            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = claimsPrincipal
                }
            };

            _userInfoRepoMock.Setup(r => r.GetUserInfoAsync(It.IsAny<string>())).ReturnsAsync(fakeRepoReturn);
            var result = await _controller.GetUserInfo();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<ApiResponseRegisterDto>(okResult.Value);

            Assert.True(response.Success);
            Assert.Equal("User info returned", response.Message);
            Assert.Equal("ValidID", response.UserInfoData.UserId);
        }

        [Fact]
        public async Task GetUserInfo_NotFound_HavingInvalidIDinToken()
        {
            UserInfoDto fakeRepoReturn = null;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "ValidToken")
            };

            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = claimsPrincipal
                }
            };

            _userInfoRepoMock.Setup(r => r.GetUserInfoAsync(It.IsAny<string>())).ReturnsAsync(fakeRepoReturn);
            var result = await _controller.GetUserInfo();

            var okResult = Assert.IsType<NotFoundObjectResult>(result);
            var response = Assert.IsType<ApiResponseRegisterDto>(okResult.Value);

            Assert.False(response.Success);
            Assert.Equal("User id not found", response.Message);
        }
    }
}
