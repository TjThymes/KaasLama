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

        // Register Tests
        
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

            var fakeRepoReturn = new AuthResponseDto
            {
                UserId = "DitIsEenValidUserID",
                Email = "JohnPork@gmail.com",
                Token = "DitIsEenValidToken"
            };

            _authRepoMock.Setup(r => r.RegisterAsync(It.IsAny<RegisterRequestDto>())).ReturnsAsync(fakeRepoReturn);
            var result = await _controller.RegisterAccount(request);

            var okRequest = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(okRequest.Value);

            Assert.True(body.Success);
            Assert.Equal("Account registered successfully.", body.Message);
            Assert.NotNull(body.Data);
        }
        [Fact]
        public async Task RegisterAccount_BadRequest_AlreadyRegisteredAccount()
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
            AuthResponseDto response = null;
            _authRepoMock.Setup(r => r.RegisterAsync(It.IsAny<RegisterRequestDto>())).ReturnsAsync(response);
            var result = await _controller.RegisterAccount(request);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(badRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("Account not registered", body.Message);
        }
        
        //Login Tests
        
        [Fact]
        public async Task LoginAccount_BadRequest_WhenRequestIsNull()
        {

            var result = await _controller.LoginAccount(null);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(badRequest.Value);

            Assert.NotNull(badRequest.Value);



            Assert.False(body.Success);
            Assert.Equal("Request body is null", (string)body.Message);

        }
        [Fact]
        public async Task LoginAccount_Ok_WhenRequestIsValid()
        {
            LoginRequestDto request = new LoginRequestDto
            {
                Email = "JohnPork@gmail.com",
                Password = "JohnPork@7,"
            };

            var fakeRepoReturn = new AuthResponseDto
            {
                UserId = "DitIsEenValidUserID",
                Email = "JohnPork@gmail.com",
                Token = "DitIsEenValidToken"
            };

            _authRepoMock.Setup(r => r.LoginAsync(It.IsAny<LoginRequestDto>())).ReturnsAsync(fakeRepoReturn);
            var result = await _controller.LoginAccount(request);

            var okRequest = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(okRequest.Value);

            Assert.True(body.Success);
            Assert.Equal("Account logged in successfully.", body.Message);
            Assert.NotNull(body.Data);
        }

        [Fact]
        public async Task LoginAccount_BadRequest_AlreadyRegisteredAccount()
        {
            LoginRequestDto request = new LoginRequestDto
            {
                Email = "JohnPork@gmail.com",
                Password = "ikprobeerinteloggenbijiemandanders"
            };
            AuthResponseDto response = null;
            _authRepoMock.Setup(r => r.LoginAsync(It.IsAny<LoginRequestDto>())).ReturnsAsync(response);
            var result = await _controller.LoginAccount(request);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(badRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("User Login Failed", body.Message);
        }

    }
}
