using System.Security.Claims;
using KaasLamaBackend.Interfaces;
using KaasLamaBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;    

namespace KaasLamaBackend.Controllers
{
    [ApiController]
    [Route("/Treatment")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class TreatmentController : ControllerBase
    {
        private readonly ITreatmentRepository _treatmentRepository;

        public TreatmentController(ITreatmentRepository treatmentRepository)
        {
            _treatmentRepository = treatmentRepository;
        }

        [HttpGet("progress")]
        public async Task<IActionResult> GetUserTreatmentProgress()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized("User ID not found in token.");

            if(!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized("Invalid User ID format.");

            var progressList = await _treatmentRepository.GetUserTreatmentProgressAsync(userId);

            return Ok(progressList);
        }

        [HttpGet("step/{treatmentStepId:guid}")]
        public async Task<IActionResult> GetTreatmentStep(Guid treatmentStepId)
        {
            var treatmentStep = await _treatmentRepository.GetTreatmentStepAsync(treatmentStepId);

            if (treatmentStep == null)
                return NotFound("Treatment step not found.");

            return Ok(treatmentStep);
        }

        [HttpPut("complete/{treatmentProgressId:guid}")]
        public async Task<IActionResult> SetTreatmentCompleted(Guid treatmentProgressId, [FromBody] bool state)
        {
            var updated = await _treatmentRepository.SetTreatmentCompletedAsync(treatmentProgressId, state);

            if (!updated)
                return NotFound("Treatment progress not found.");

            return Ok(new { message = "Treatment progress updated successfully." });
        }
        [HttpPost("CreateTreatment", Name = "CreateChildTreatment")]
        public async Task<ActionResult> CreateTreatment(ChildTreatment treatment)
        {
            await _treatmentRepository.CreateTreatmentAsync(treatment);
            return Ok();
        }

        [HttpGet("childtreatment/{childTreatmentId}/steps")]
        public async Task<ActionResult<IEnumerable<TreatmentSteps>>> GetStepsByChildTreatmentId(Guid childTreatmentId)
        {
            var steps = await _treatmentRepository.GetAllStepsByChildTreatmentIdAsync(childTreatmentId);
            return Ok(steps);
        }
    }
}