using AutoMapper;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Common;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using MediatR;

namespace MaktabTaha.Application.Features.onvaniPage.Command.ManagerAccept
{
    public class OnvaniPageManagerAcceptHandler : IRequestHandler<OnvaniPageManagerAcceptCommand, OperationResult<OnvaniPage>>
    {
        private readonly IOnvaniPageRepository _onvaniPageRepository;
        private readonly IMapper _mapper;
        private readonly IMedicalPensionRepository _medicalPensionRepository;
        private readonly ICaseDonorHelpsOnvaniRepository _caseDonorHelpsOnvaniRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMedicalTemporaryRepository _medicalTemporaryRepository;

        public OnvaniPageManagerAcceptHandler(IOnvaniPageRepository repository, IMapper mapper, IMedicalPensionRepository medicalPensionRepository, ICaseDonorHelpsOnvaniRepository caseDonorHelpsOnvaniRepository, IUnitOfWork unitOfWork, IMedicalTemporaryRepository medicalTemporaryRepository)
        {
            _onvaniPageRepository = repository;
            _mapper = mapper;
            _medicalPensionRepository = medicalPensionRepository;
            _caseDonorHelpsOnvaniRepository = caseDonorHelpsOnvaniRepository;
            _unitOfWork = unitOfWork;
            _medicalTemporaryRepository = medicalTemporaryRepository;
        }

        public async Task<OperationResult<OnvaniPage>> Handle(OnvaniPageManagerAcceptCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<OnvaniPage>();
            var onvaniPage = await _onvaniPageRepository.FirstOrDefaultWithTrack(x => x.Id == request.Id);
            if (onvaniPage == null) return operation.Failure("برگه عنوانی یافت نشد");
            if (onvaniPage.ManagerTasvibStatusId == 2) return operation.Failure("برگه عنوانی توسط مدیر تایید شده است");
            if (onvaniPage.TasvibStatusId != 2) return operation.Failure("برگه عنوانی تصویب نشده است و نمیتواند تایید مدیر شود");



            var helps = await _caseDonorHelpsOnvaniRepository.GetHelpsForManagerOnvani(request.Id);

            try
            {
                await _unitOfWork.ExecuteInTransactionAsync(
                    async ct =>
                    {
                        var groupedHelps = helps.GroupBy(x => x.RequestTypeId);
                        foreach (var group in groupedHelps)
                        {
                            if (group.Key == 2) // مستمری درمان
                            {

                                var medicalPension = new MedicalPension
                                {
                                    ApproveDate = PersianDateHelper.FromGregorianDateTime(DateTime.Now),
                                    OnvaniPageId = onvaniPage.Id,
                                    CaseNumber = onvaniPage.CaseNumber,
                                    MonthlyMoneyAmount = group.Sum(x => x.MoneyAmount),
                                    StartDate = PersianDateHelper.FromGregorianDateTime(
                                        group.First().FromDate.Value
                                    ),

                                    FinishDate = PersianDateHelper.FromGregorianDateTime(
                                        group.First().ToDate.Value
                                    ),
                                    MedicalPensionStatus = ActiveStatusEnum.Active,
                                    MedicalCostTypesId = group.Select(x => x.MedicalCostTypesId).FirstOrDefault(),
                                };
                                await _medicalPensionRepository.CreateNoSave(medicalPension);
                            }

                            if (group.Key == 3) // درمان مقطعی 
                            {
                                var medicalTemporary = new MedicalTemporary
                                {
                                    OnvaniPageId = onvaniPage.Id,
                                    CaseNumber = onvaniPage.CaseNumber,
                                    ApproveDate = PersianDateHelper.FromGregorianDateTime(DateTime.Now),
                                    MoneyAmount = group.Where(x => x.OnvaniPageId == onvaniPage.Id).Select(x => x.MoneyAmount).FirstOrDefault(),
                                    PatientNationalCode = group.SelectMany(x => x.Case.CasePersons.Select(x => x.Person.NationalCode)).FirstOrDefault(),
                                    MedicalCostTypesId = group.Select(x => x.MedicalCostTypesId).FirstOrDefault(),
                                    MedicalTemporaryStatus = ActiveStatusEnum.Active,
                                    MedicalTemporaryPayStatus = PayStatusEnum.WaitingPayment

                                };
                                await _medicalTemporaryRepository.CreateNoSave(medicalTemporary);
                            }
                        }

                        onvaniPage.ManagerTasvibStatusId = request.ManagerTasvibStatusId;
                        await _unitOfWork.SaveChangesAsync(ct);
                    },
                    cancellationToken);

                return operation.Succedded(onvaniPage);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return operation.Failure("خطا در ثبت تایید مدیر در برگه عنوانی و کمک های مربوط به آن پرونده. هیچ یک از عملیات ها انجام نمیشوند " + ex.Message);

            }

        }
    }
}
