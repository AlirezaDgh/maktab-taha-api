using MaktabTaha.Application.DTO_s.medicalPensionPay.Search;
using MaktabTaha.Application.Features.medicalPensionPay.Command.Create;
using MaktabTaha.Application.Features.medicalPensionPay.Command.Delete;
using MaktabTaha.Application.Features.medicalPensionPay.Command.Update;
using MaktabTaha.Application.Features.medicalPensionPay.Query.List;
using MaktabTaha.Application.Features.medicalPensionPay.Query.Single;
using Microsoft.AspNetCore.Mvc;

namespace MaktabTaha.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalPensionPayController : BaseApiController
    {
        [HttpPost]
        public async Task<IActionResult> CreateMedicalPension(CreateMedicalPensionPayCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedicalPensionPay(int id)
        {
            return Ok(await Mediator.Send(new DeleteMedicalPensionPayCommand { Id = id }));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMedicalPensionPay(int id, UpdateMedicalPensionPayCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest();
            }
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("List")]
        public async Task<IActionResult> GetMedicalPensionPaysForCreate([FromQuery] SearchMedicalPensionPayDTO filters)
        {
            return Ok(await Mediator.Send(new GetMedicalPensionPayListCommand { Filters = filters }));
        }

        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetSingleMedicalPensionPay(int id)
        {
            return Ok(await Mediator.Send(new GetSingleMedicalPensionPayCommand { Id = id }));
        }
    }
}
