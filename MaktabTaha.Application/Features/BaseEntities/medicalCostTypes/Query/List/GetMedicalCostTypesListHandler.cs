using AutoMapper;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories.BaseEntities;
using MaktabTaha.Domain.Entites.BaseEntities;
using MediatR;

namespace MaktabTaha.Application.Features.baseEntities.medicalCostTypes.Query.List
{
    public class GetMedicalCostTypesListHandler : IRequestHandler<GetMedicalCostTypesListCommand, OperationResult<List<MedicalCostTypes>>>
    {
        private readonly IMedicalCostTypesRepository? _repository;

        public GetMedicalCostTypesListHandler(IMedicalCostTypesRepository? repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<List<MedicalCostTypes>>> Handle(GetMedicalCostTypesListCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<List<MedicalCostTypes>>();

            var medicalCostTypes = await _repository.List();

            return operation.Succedded(medicalCostTypes);
        }
    }
}
