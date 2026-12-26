using MaktabTaha.Application.DTO_s.lifePensionPay.List;
using MaktabTaha.Application.DTO_s.medicalPensionPay.List;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Common;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPensionPay.Query.List
{
    public class GetMedicalPensionPayListHandler : IRequestHandler<GetMedicalPensionPayListCommand, OperationResult<List<ListMedicalPensionPayDTO>>>
    {
        private readonly IMedicalPensionPayRepository _repository;

        public GetMedicalPensionPayListHandler(IMedicalPensionPayRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<List<ListMedicalPensionPayDTO>>> Handle(GetMedicalPensionPayListCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<List<ListMedicalPensionPayDTO>>();
            if (!PersianDateHelper.IsValid($"{request.Filters.Year}/{request.Filters.Month}/01"))
                return operation.Failure("تاریخ معتبر نمیباشد");

            var medicalPensions = await _repository.GetMedicalPensionPayList(request.Filters);

            return operation.Succedded(medicalPensions);
        }
    }
}
