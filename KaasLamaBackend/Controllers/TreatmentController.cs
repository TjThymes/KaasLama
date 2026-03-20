using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KaasLamaBackend.Controllers
{
    [ApiController]
    [Route("Treatment")]
    public class TreatmentController : ControllerBase
    {
        //

        [HttpPost("{CreateTreatment}", Name = "CreateChildTreatment")]
        public async Task<ActionResult> CreateTreatment()
        {
            return Ok();
        }

        [HttpGet(Name = "GetTreatmentInfo")]
        public async Task<ActionResult> GetTreatment()
        {
            return Ok();
        }

        //


    }
}
