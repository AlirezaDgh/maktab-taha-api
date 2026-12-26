using AutoMapper;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPensionPay.Command.Update
{
    public class UpdateMedicalPensionPayHandler : IRequestHandler<UpdateMedicalPensionPayCommand, OperationResult<MedicalPensionPay>>
    {
        private readonly IMedicalPensionPayRepository _medicalPensionPayRepository;
        private readonly IMapper _mapper;

        public UpdateMedicalPensionPayHandler(IMedicalPensionPayRepository medicalPensionPayRepository, IMapper mapper)
        {
            _medicalPensionPayRepository = medicalPensionPayRepository;
            _mapper = mapper;
        }

        public async Task<OperationResult<MedicalPensionPay>> Handle(UpdateMedicalPensionPayCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<MedicalPensionPay>();
            var pensionPay = await _medicalPensionPayRepository.FirstOrDefault(x => x.Id == request.Id);
            if (pensionPay == null) return operation.Failure("پرداخت مستمری درمان یافت نشد");

            _mapper.Map(request, pensionPay);
            await _medicalPensionPayRepository.Update(pensionPay);
            return operation.Succedded(pensionPay);
        }
    }
}
