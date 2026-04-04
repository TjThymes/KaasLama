using Azure.Core;
using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using KaasLamaBackend.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Security.Claims;
using static System.Net.Mime.MediaTypeNames;

namespace KaasLamaBackend.Controllers
{
    [ApiController]
    [Route("/Treatment")]
    public class TreatmentController : ControllerBase
    {
        private readonly ITreatmentRepository _treatmentRepository;

        public TreatmentController(ITreatmentRepository treatmentRepository)
        {
            _treatmentRepository = treatmentRepository;
        }

        [HttpGet("progress", Name = "GetUserTreatmentProgress")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> GetUserTreatmentProgress()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponseDto
                {
                    Success = false,
                    Message = "User ID not found in token."
                });

            if (!Guid.TryParse(userId, out var user))
                return Unauthorized(new ApiResponseDto
                {
                    Success = false,
                    Message = "Invalid User ID format."
                });

            var progressList = await _treatmentRepository.GetUserTreatmentProgressAsync(user);

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Succesfully returned progress",
                ListTreatmentProgressDtoData = progressList
            });
        }

        // Authorized Get treatment step details
        [HttpGet("step/{treatmentStepId:guid}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> GetTreatmentStep(Guid treatmentStepId)
        {
            if (treatmentStepId == Guid.Empty)
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Treatment stepID is empty."
                });
            var treatmentStep = await _treatmentRepository.GetTreatmentStepAsync(treatmentStepId);

            if (treatmentStep == null)
                return NotFound(new ApiResponseDto
                {
                    Success = false,
                    Message = "Treatment step not found."
                });


            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Succesfully returned steps",
                TreatmentStepsData = treatmentStep
            });
        }

        [Authorize]
        [HttpPut("SetTreatmentCompleted")]
        public async Task<ActionResult> SetTreatmentCompleted([FromBody] UpdateTreatmentProgressDto request)
        {
            if (request == null)
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Request is null."
                });


            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

            if (userIdClaim == null || string.IsNullOrEmpty(userIdClaim.Value))
            {
                return Unauthorized(new ApiResponseDto
                {
                    Success = false,
                    Message = "User ID not found in token."
                });
            }

            if (!Guid.TryParse(userIdClaim.Value, out Guid userId))
            {
                return BadRequest(new ApiResponseDto {
                    Success = false,
                    Message = "Invalid user ID format."
                });
            }

            var result = await _treatmentRepository.SetTreatmentCompletedAsync(
                userId,
                request.TreatmentStepId,
                request.State
            );

            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Treatment progress updated successfully.",
            });
        }

        [HttpPost("CreateTreatment", Name = "CreateChildTreatment")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult> CreateTreatment(ChildTreatment treatment)
        {
            if (treatment == null)
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Request is null",
                });

            if (string.IsNullOrEmpty(treatment.ChildTreatmentName.Trim()))
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Request is bad",
                });
            await _treatmentRepository.CreateTreatmentAsync(treatment);
            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Treatment created successfully.",
            });
        }

        [HttpGet("childtreatment/{childTreatmentId}/steps", Name = "GetTreatmentStepsByChildTreatmentId")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult> GetStepsByChildTreatmentId(Guid childTreatmentId)
        {
            if (string.IsNullOrEmpty(childTreatmentId.ToString()) || childTreatmentId == Guid.Empty)
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "TreatmentID is null",
                });
            var steps = await _treatmentRepository.GetAllStepsByChildTreatmentIdAsync(childTreatmentId);
            if (steps == null)
                return NotFound(new ApiResponseDto
                {
                    Success = false,
                    Message = "No steps linked to ID"
                });
            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Returned steps succesfully",
                ListTreatmentStepsData = steps.ToList()
            });
        }
        [HttpPost("CreateTreatmentStep", Name = "CreateTreatmentStep")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult> CreateTreatmentStep(TreatmentSteps treatmentSteps)
        {
            if (treatmentSteps == null)
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Request is null",
                });
            var request= await _treatmentRepository.CreateTreatmentStepAsync(treatmentSteps);
            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Treatment created succesfully",
                TreatmentStepsData = request
            });
        }
        [HttpDelete("TreatmentStep", Name = "DeleteTreatmentStepById")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult> DeleteTreatmentStep(Guid stepId)
        {
            var deleted = await _treatmentRepository.DeleteTreatmentStepAsync(stepId);
            if (deleted == null)
                return NotFound($"{stepId} has matching ID's");
            return Ok();
        }
        [HttpGet("GetLastTreatmentStepCompleted")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult> GetLastCompletedStepByUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponseDto
                {
                    Success = false,
                    Message = "UserID not found in token"
                });

            if (!Guid.TryParse(userId, out var user))
                return Unauthorized(new ApiResponseDto
                {
                    Success = false,
                    Message = "Invalid UserID format"
                });

            var lastStep = await _treatmentRepository.GetLastCompletedStepsByUserAsync(user);
            if (lastStep == null)
                return NotFound(new ApiResponseDto
                {
                    Success = false,
                    Message = "No completed steps found"
                });
            return Ok(new ApiResponseDto
            {
                Success = true,
                Message = "Returned steps",
                ListTreatmentProgressData = lastStep
            });
        }
        





        }
    }