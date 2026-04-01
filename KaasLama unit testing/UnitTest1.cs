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
            bool succes;
            var result = await _controller.RegisterAccount(null);
            if (result == "")
            { return succes = true; }
            
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            dynamic body = badRequest.Value;
            Assert.False(body.success);
            Assert.Equal("Account not registered.", (string)body.message);

        }
    }
}
