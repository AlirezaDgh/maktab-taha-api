using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPensionPay.Command.Delete
{
    public class DeleteMedicalPensionPayHandler : IRequestHandler<DeleteMedicalPensionPayCommand, OperationResult<bool>>
    {
        private readonly IMedicalPensionPayRepository _repository;

        public DeleteMedicalPensionPayHandler(IMedicalPensionPayRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult<bool>> Handle(DeleteMedicalPensionPayCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<bool>();
            var pensionPay = await _repository.FirstOrDefault(x => x.Id == request.Id);
            if (pensionPay == null) return operation.Failure("پرداخت مستمری درمان یافت نشد");

            await _repository.Delete(pensionPay);
            return operation.Succedded(true);

        }
    }
}
