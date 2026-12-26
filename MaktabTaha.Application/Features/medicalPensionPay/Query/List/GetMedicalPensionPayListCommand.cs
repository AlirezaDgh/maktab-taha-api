using MaktabTaha.Application.DTO_s.medicalPensionPay.List;
using MaktabTaha.Application.DTO_s.medicalPensionPay.Search;
using MaktabTaha.Application.Helpers;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPensionPay.Query.List
{
    public class GetMedicalPensionPayListCommand : IRequest<OperationResult<List<ListMedicalPensionPayDTO>>>
    {
        public SearchMedicalPensionPayDTO Filters { get; set; }

    }
}
