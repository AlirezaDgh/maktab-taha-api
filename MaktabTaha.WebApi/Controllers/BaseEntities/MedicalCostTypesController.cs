using MaktabTaha.Application.Features.baseEntities.maritalStatus.Query.List;
using MaktabTaha.Application.Features.baseEntities.medicalCostTypes.Query.List;
using Microsoft.AspNetCore.Mvc;

namespace MaktabTaha.WebApi.Controllers.BaseEntities
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalCostTypesController : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> MedicalCostTypesList()
        {
            return Ok(await Mediator.Send(new GetMedicalCostTypesListCommand()));
        }
    }
}
