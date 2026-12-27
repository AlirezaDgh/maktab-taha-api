using MaktabTaha.Application.Helpers;
using MaktabTaha.Domain.Entites.BaseEntities;
using MediatR;

namespace MaktabTaha.Application.Features.baseEntities.medicalCostTypes.Query.List
{
    public class GetMedicalCostTypesListCommand : IRequest<OperationResult<List<MedicalCostTypes>>>
    {
    }
}
