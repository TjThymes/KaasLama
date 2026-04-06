using KaasLamaBackend.Controllers;
using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using KaasLamaBackend.Models;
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
using static System.Net.Mime.MediaTypeNames;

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
            var body = Assert.IsType<ApiResponseDto>(okRequest.Value);

            Assert.True(body.Success);
            Assert.Equal("Succesfully returned progress", body.Message);
            Assert.Equal(fakeRepoReturn, body.ListTreatmentProgressDtoData);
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

            var unauthorizedRequest = Assert.IsType<UnauthorizedObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(unauthorizedRequest.Value);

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

            var unauthorizedRequest = Assert.IsType<UnauthorizedObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(unauthorizedRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("User ID not found in token.", body.Message);
        }

        // GetTreatmentStepsByID

        [Fact]
        public async Task GetTreatmentStepsByID_Ok_WhenRequestIsValid()
        {
            var stepId = Guid.NewGuid();

            TreatmentSteps fakeRepoReturn = new TreatmentSteps
            {
                TreatmentSteps_ID = Guid.NewGuid(),
                StepNumber = 67,
                Title = "Test",
                Description = "Test",
                ChildTreatment_ID = Guid.NewGuid()
            };
            

            _treatmentRepoMock.Setup(r => r.GetTreatmentStepAsync(It.IsAny<Guid>())).ReturnsAsync(fakeRepoReturn);

            var result = await _controller.GetTreatmentStep(stepId);

            var okRequest = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(okRequest.Value);

            Assert.True(body.Success);
            Assert.Equal("Succesfully returned steps", body.Message);
            Assert.Equal(fakeRepoReturn, body.TreatmentStepsData);
        }

        [Fact]
        public async Task GetTreatmentStepsByID_BadRequest_WhenIDNonExistant()
        {
            Guid stepId = Guid.NewGuid();

            TreatmentSteps fakeRepoReturn = null;

            _treatmentRepoMock.Setup(r => r.GetTreatmentStepAsync(It.IsAny<Guid>())).ReturnsAsync(fakeRepoReturn);

            var result = await _controller.GetTreatmentStep(stepId);

            var notFoundRequest = Assert.IsType<NotFoundObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(notFoundRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("Treatment step not found.", body.Message);
        }

        [Fact]
        public async Task GetTreatmentStepsByID_BadRequest_WhenIDEmpty()
        {
            Guid stepId = Guid.Empty;

            var result = await _controller.GetTreatmentStep(stepId);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(badRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("Treatment stepID is empty.", body.Message);
        }

        // PutCompletedStepByID

        [Fact]
        public async Task PutCompletedStepByID_BadRequest_WhenRequestIsNull()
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

            _treatmentRepoMock.Setup(r => r.SetTreatmentCompletedAsync(It.IsAny<Guid>(),It.IsAny<Guid>(),It.IsAny<bool>()))
                .ReturnsAsync(false);

            UpdateTreatmentProgressDto request = null;
            var result = await _controller.SetTreatmentCompleted(request);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(badRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("Request is null.", body.Message);
        }

        [Fact]
        public async Task PutCompletedStepByID_BadRequest_WhenRequestUserIDIsInvalid()
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "Heelvalid")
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

            UpdateTreatmentProgressDto request = new UpdateTreatmentProgressDto
            {
                State = true,
                TreatmentStepId = Guid.NewGuid()
            };
            var result = await _controller.SetTreatmentCompleted(request);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(badRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("Invalid user ID format.", body.Message);
        }

        [Fact]
        public async Task PutCompletedStepByID_Unauthorized_WhenRequestUserIDInTokenNotFound()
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

            UpdateTreatmentProgressDto request = new UpdateTreatmentProgressDto
            {
                State = true,
                TreatmentStepId = Guid.NewGuid()
            };
            var result = await _controller.SetTreatmentCompleted(request);

            var unauthorizedRequest = Assert.IsType<UnauthorizedObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(unauthorizedRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("User ID not found in token.", body.Message);
        }

        // CreateChildTreatment

        [Fact]
        public async Task CreateTreatment_Ok_WhenValidRequest()
        {
            var request = new ChildTreatment
            {
                CareProvider = new CareProvider(),
                CareProvider_ID = Guid.NewGuid(),
                ChildTreatmentName = "Jake Porkie",
                ChildTreatment_ID = Guid.NewGuid(),
                TreatmentSteps = new List<TreatmentSteps>()
            };
            
            var result = await _controller.CreateTreatment(request);

            var okRequest = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(okRequest.Value);

            Assert.True(body.Success);
            Assert.Equal("Treatment created successfully.", body.Message);
        }

        [Fact]
        public async Task CreateTreatment_BadRequest_WhenRequestIsNull()
        {
            ChildTreatment request = null;

            var result = await _controller.CreateTreatment(request);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(badRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("Request is null", body.Message);
        }

        [Fact]
        public async Task CreateTreatment_BadRequest_WhenRequestIsInvalid()
        {
            ChildTreatment request = new ChildTreatment
            {
                ChildTreatmentName = ""
            };
            

            var result = await _controller.CreateTreatment(request);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(badRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("Request is bad", body.Message);

        }

        // GetAllStepsByChildTreatmentID

        [Fact]
        public async Task GetAllStepsByChildTreatmentID_BadRequest_RequestIsEmpty()
        {
            Guid treatmentID = Guid.Empty;
            
            var result = await _controller.GetStepsByChildTreatmentId(treatmentID);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(badRequest.Value);
            Assert.False(body.Success);
            Assert.Equal("TreatmentID is null", body.Message);
        }


        [Fact]
        public async Task GetAllStepsByChildTreatmentID_Ok_ValidRequest()
        {
            Guid treatmentID = Guid.NewGuid();

            var fakeRepoResponse = new List<TreatmentSteps>
                {
                    new TreatmentSteps { StepNumber = 67, Title = "wow", ChildTreatment_ID = Guid.NewGuid() }
                };

            _treatmentRepoMock.Setup(r => r.GetAllStepsByChildTreatmentIdAsync(It.IsAny<Guid>())).ReturnsAsync(fakeRepoResponse);

            var result = await _controller.GetStepsByChildTreatmentId(treatmentID);

            var okRequest = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(okRequest.Value);
            Assert.True(body.Success);
            Assert.Equal("Returned steps succesfully", body.Message);
            Assert.Equal(fakeRepoResponse, body.ListTreatmentStepsData);
        }

        [Fact]
        public async Task GetAllStepsByChildTreatmentID_NotFound_NonExistingID()
        {
            Guid treatmentID = Guid.NewGuid();

            List<TreatmentSteps> fakeRepoResponse = null;

            _treatmentRepoMock.Setup(r => r.GetAllStepsByChildTreatmentIdAsync(It.IsAny<Guid>())).ReturnsAsync(fakeRepoResponse);

            var result = await _controller.GetStepsByChildTreatmentId(treatmentID);

            var notFoundRequest = Assert.IsType<NotFoundObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(notFoundRequest.Value);
            Assert.False(body.Success);
            Assert.Equal("No steps linked to ID", body.Message);
        }

        // CreateTreatmentStep

        [Fact]
        public async Task CreateTreatmentStep_BadRequest_WhenRequestNull()
        {
            TreatmentSteps request = null;

            var result = await _controller.CreateTreatmentStep(request);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(badRequest.Value);
            Assert.False(body.Success);
            Assert.Equal("Request is null", body.Message);
        }
        [Fact]
        public async Task CreateTreatmentStep_Ok_WhenValidRequest()
        {
            var request = new TreatmentSteps { StepNumber = 67, Title = "wow", ChildTreatment_ID = Guid.NewGuid() };

            _treatmentRepoMock
                .Setup(r => r.CreateTreatmentStepAsync(It.IsAny<TreatmentSteps>()))
                .ReturnsAsync(request);

            var result = await _controller.CreateTreatmentStep(request);

            var okRequest = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(okRequest.Value);
            Assert.True(body.Success);
            Assert.Equal("Treatment created succesfully", body.Message);
            Assert.Equal(request, body.TreatmentStepsData);
        }

        // GetLastTreatmentStepCompleted

        [Fact]
        public async Task GetLastTreatmentStepCompleted_Ok_WhenValidUserId()
        {
            var userID = Guid.NewGuid();
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userID.ToString())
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

            var fakeRepoResponse = new List<TreatmentProgress>
            {
                new TreatmentProgress { IsCompleted = true, TreatmentProgress_ID = Guid.NewGuid() }
            };


            _treatmentRepoMock.Setup(r => r.GetLastCompletedStepsByUserAsync(It.IsAny<Guid>())).ReturnsAsync(fakeRepoResponse);

            var result = await _controller.GetLastCompletedStepByUserId();

            var okReq = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(okReq.Value);

            Assert.True(body.Success);
            Assert.Equal("Returned steps", body.Message);
            Assert.Equal(fakeRepoResponse, body.ListTreatmentProgressData);
        }

        [Fact]
        public async Task GetLastTreatmentStepCompleted_Unauthorized_WhenNonExistingUserId()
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

            var result = await _controller.GetLastCompletedStepByUserId();

            var unAuthedReq = Assert.IsType<UnauthorizedObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(unAuthedReq.Value);

            Assert.False(body.Success);
            Assert.Equal("UserID not found in token", body.Message);
        }

        [Fact]
        public async Task GetLastTreatmentStepCompleted_Unauthorized_WhenInvalidUserId()
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "uhh dit is geen guid id????")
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

            var result = await _controller.GetLastCompletedStepByUserId();

            var unAuthedReq = Assert.IsType<UnauthorizedObjectResult>(result);
            var body = Assert.IsType<ApiResponseDto>(unAuthedReq.Value);

            Assert.False(body.Success);
            Assert.Equal("Invalid UserID format", body.Message);
        }
    }
}
