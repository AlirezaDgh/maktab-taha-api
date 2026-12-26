using MaktabTaha.Application.Helpers;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPensionPay.Command.Delete
{
    public class DeleteMedicalPensionPayCommand : IRequest<OperationResult<bool>>
    {
        public int Id { get; set; }
    }
}
