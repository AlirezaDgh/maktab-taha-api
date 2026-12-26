using AutoMapper;
using MaktabTaha.Application.DTO_s.medicalPensionPay.Single;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPensionPay.Query.Single
{
    public class GetSingleMedicalPensionPayHandler : IRequestHandler<GetSingleMedicalPensionPayCommand, OperationResult<SingleMedicalPensionPayDTO>>
    {
        private readonly IMedicalPensionPayRepository _medicalPensionPayRepository;
        private readonly IMapper _mapper;

        public GetSingleMedicalPensionPayHandler(IMedicalPensionPayRepository medicalPensionPayRepository, IMapper mapper)
        {
            _medicalPensionPayRepository = medicalPensionPayRepository;
            _mapper = mapper;
        }

        public async Task<OperationResult<SingleMedicalPensionPayDTO>> Handle(GetSingleMedicalPensionPayCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<SingleMedicalPensionPayDTO>();
            var medicalPensionPay = await _medicalPensionPayRepository.FirstOrDefault(x => x.Id == request.Id);
            if (medicalPensionPay == null) return operation.Failure("پرداخت مستمری درمان یافت نشد");

            var mappedData = _mapper.Map<SingleMedicalPensionPayDTO>(medicalPensionPay);
            return operation.Succedded(mappedData);
        }
    }
}
