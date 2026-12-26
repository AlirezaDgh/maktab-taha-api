using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Common;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPensionPay.Command.Create
{
    public class CreateMedicalPensionPayHandler : IRequestHandler<CreateMedicalPensionPayCommand, OperationResult<bool>>
    {
        private readonly IMedicalPensionPayRepository _medicalPensionPayRepository;
        private readonly IMedicalPensionRepository _medicalPensionRepository;

        public CreateMedicalPensionPayHandler(IMedicalPensionPayRepository medicalPensionPayRepository, IMedicalPensionRepository medicalPensionRepository)
        {
            _medicalPensionPayRepository = medicalPensionPayRepository;
            _medicalPensionRepository = medicalPensionRepository;
        }

        public async Task<OperationResult<bool>> Handle(CreateMedicalPensionPayCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<bool>();
            var requestCount = request.CreateList.Count;
            var paidCount = 0;

            foreach (var item in request.CreateList)
            {
                var medicalPension = await _medicalPensionRepository.FirstOrDefault(x => x.Id == item.MedicalPensionId);
                var medicalPensionPays = await _medicalPensionPayRepository.GetMedicalPensionPaysForNotPaid(item.MedicalPensionId);
                var PaidMedicalPension = medicalPensionPays.Any(x => x.Stage == item.Stage);

                if (medicalPension.MedicalPensionStatus == MedicalPensionStatusEnum.Active && !PaidMedicalPension)
                {

                    var medicalPensionPay = new MedicalPensionPay
                    {
                        MedicalPensionId = item.MedicalPensionId,
                        PayDate = PersianDateHelper.FromGregorianDateTime(DateTime.Now),
                        CaseNumber = item.CaseNumber,
                        MonthlyMoneyAmount = item.Money,
                        Year = item.Year,
                        Month = item.Month,
                        Stage = item.Stage,
                    };
                    await _medicalPensionPayRepository.Create(medicalPensionPay);
                    paidCount++;
                }
            }

            return operation.Succedded(true, $"{paidCount} تا از {requestCount} تا مستمری درمان پرداخت شد");
        }
    }
}
