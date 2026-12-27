using AutoMapper;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using MediatR;

namespace MaktabTaha.Application.Features.medicalTemporary.Command.Pay
{
    public class PayMedicalTemporaryHandler : IRequestHandler<PayMedicalTemporaryCommand, OperationResult<MedicalTemporary>>
    {
        private readonly IMedicalTemporaryRepository _repository;
        private readonly IMapper _mapper;

        public PayMedicalTemporaryHandler(IMedicalTemporaryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<OperationResult<MedicalTemporary>> Handle(PayMedicalTemporaryCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<MedicalTemporary>();
            var medicalTemp = await _repository.FirstOrDefault(x => x.Id == request.Id);
            if (medicalTemp == null) return operation.Failure("درمان مقطعی وجود ندارد");
            if (medicalTemp.MedicalTemporaryStatus != ActiveStatusEnum.Active) return operation.Failure("درمان مقطعی فعال نیست");
            if (medicalTemp.MedicalTemporaryPayStatus == PayStatusEnum.Paid) return operation.Failure("درمان مقطعی مورد نظر قبلا پرداخت شده است");

            _mapper.Map(request, medicalTemp);
            await _repository.SaveChanges();

            return operation.Succedded(medicalTemp);

        }
    }
}
