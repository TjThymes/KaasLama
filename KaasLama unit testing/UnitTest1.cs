using Xunit;
using Moq;
using KaasLamaBackend.Interfaces;
using KaasLamaBackend.Controllers;
using KaasLamaBackend.Data.Data_Transfer_Object;
using Microsoft.AspNetCore.Mvc;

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
        public async Task RegisterAccount_Succes_WhenRequestIsValid()
        {
            var request = new RegisterRequestDto
            {
                Email = { }
            };
        }
    }
}
