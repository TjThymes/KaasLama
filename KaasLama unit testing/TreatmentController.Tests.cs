using KaasLamaBackend.Controllers;
using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Moq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace KaasLama_unit_testing
{
    public class TreatmentControllerTests
    {
        private Mock<ITreatmentRepository> _treatmentRepoMock;
        private TreatmentController _controller;


        public TreatmentControllerTests()
        {
            _treatmentRepoMock = new Mock<ITreatmentRepository>();
            _controller = new TreatmentController(_treatmentRepoMock.Object);
        }

        // GetUserTreatmentProgress

        [Fact]
        public async Task GetProgressRequest_Ok_WhenRequestIsValidUser()
        {
            var userId = Guid.NewGuid();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString())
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

            List<TreatmentProgressDto> fakeRepoReturn = new List<TreatmentProgressDto>
            {
                new TreatmentProgressDto{
                IsCompleted = true,
                StepNumber = 67,
                TreatmentProgressId = Guid.NewGuid(),
                TreatmentStepId = Guid.NewGuid()
                }
            };

            _treatmentRepoMock.Setup(r => r.GetUserTreatmentProgressAsync(It.IsAny<Guid>())).ReturnsAsync(fakeRepoReturn);

            var result = await _controller.GetUserTreatmentProgress();

            var okRequest = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(okRequest.Value);

            Assert.True(body.Success);
            Assert.Equal("Succesfully returned progress", body.Message);
            Assert.Equal(fakeRepoReturn, body.TreatmentProgressData);
        }

        [Fact]
        public async Task GetProgressRequest_401_WhenInvalidIDFormat()
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "Dit is geen Guid wat de heeeeeeeeeeeeeeeell")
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

            var result = await _controller.GetUserTreatmentProgress();

            var okRequest = Assert.IsType<UnauthorizedObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(okRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("Invalid User ID format.", body.Message);
        }

        [Fact]
        public async Task GetProgressRequest_401_WhenUserIDInvalidInToken()
        {

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "")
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

            var result = await _controller.GetUserTreatmentProgress();

            var okRequest = Assert.IsType<UnauthorizedObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(okRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("User ID not found in token.", body.Message);
        }

        // GetTreatmentStepsByID

        
    }
}
