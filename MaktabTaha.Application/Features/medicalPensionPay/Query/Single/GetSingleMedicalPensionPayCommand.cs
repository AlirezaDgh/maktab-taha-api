using MaktabTaha.Application.DTO_s.medicalPensionPay.Single;
using MaktabTaha.Application.Helpers;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPensionPay.Query.Single
{
    public class GetSingleMedicalPensionPayCommand : IRequest<OperationResult<SingleMedicalPensionPayDTO>>
    {
        public int Id { get; set; }

    }
}
