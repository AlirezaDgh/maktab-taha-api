using MaktabTaha.Application.DTO_s.lifePensionPay.Create;
using MaktabTaha.Application.DTO_s.medicalPensionPay.Create;
using MaktabTaha.Application.Helpers;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPensionPay.Command.Create
{
    public class CreateMedicalPensionPayCommand : IRequest<OperationResult<bool>>
    {
        public List<CreateMedicalPensionPayDTO> CreateList { get; set; }

    }
}
