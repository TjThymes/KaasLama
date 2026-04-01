using KaasLamaBackend.Controllers;
using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace KaasLamaBackend
{
    public class AuthControllerTests
    {
        private Mock<IAuthRepo> _authRepoMock;
        private AuthController _controller;
        public AuthControllerTests()
        {
            _authRepoMock = new Mock<IAuthRepo>();
            _controller = new AuthController(_authRepoMock.Object);
        }

        [Fact]

        public async Task RegisterAccount_BadRequest_WhenRequestIsNull()
        {

            var result = await _controller.RegisterAccount(null);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(badRequest.Value);

            Assert.NotNull(badRequest.Value);



            Assert.False(body.Success);
            Assert.Equal("Request body is null", (string)body.Message);

        }

        [Fact]
        public async Task RegisterAccount_Ok_WhenRequestIsValid()
        {
            RegisterRequestDto request = new RegisterRequestDto
            {
                Email = "JohnPork@gmail.com",
                ChildAge = 6,
                ChildName = "JakePork",
                StartDate = new DateOnly(2025, 1, 12),
                AvatarHead = 1,
                AvatarBody = 2,
                ChildTreatmentId = Guid.NewGuid(),
                CareProviderId = Guid.NewGuid(),
                Password = "JohnPork@7,"
            };

            var fakeRepoReturn = new ApiResponseRegisterDto
            {
                Success = true,
                Message = "Account registered successfully.",
                Data = { UserId = "DitIsEenValidId",
                Email = "JohnPork@gmail.com",
                Token = "DitIsEenValidToken"
                }
            };

            _authRepoMock.Setup(r => r.RegisterAsync(It.IsAny<RegisterRequestDto>())).ReturnsAsync(fakeRepoReturn);
            var result = await _controller.RegisterAccount(request);

            var okRequest = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(okRequest);

            Assert.True(body.Success);
            Assert.Equal("Account registered successfully.", body.Message);
            Assert.NotNull(body.Data);
        }
    }
}
