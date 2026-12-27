using MaktabTaha.Application.Features.medicalTemporary.Command.Pay;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MaktabTaha.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalTemporaryController : BaseApiController
    {
        [HttpPost("/Pay")]
        public async Task<IActionResult> PayMedicalTemporary(PayMedicalTemporaryCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
