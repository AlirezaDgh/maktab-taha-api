using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Common;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using MediatR;
using OfficeOpenXml.Drawing.Slicer.Style;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.Features.tasvib.Command.ManagerAccept
{
    public class TasvibManagerAcceptHandler : IRequestHandler<TasvibManagerAcceptCommand, OperationResult<Tasvib>>
    {
        private readonly ITasvibRepository _tasvibRepository;
        private readonly ILifePensionRepository _lifePensionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICaseDonorHelpsTasvibRepository _caseDonorHelpsTasvibRepository;
        private readonly IMedicalPensionRepository _medicalPensionRepository;
        private readonly IMedicalTemporaryRepository _medicalTemporaryRepository;
        public TasvibManagerAcceptHandler(ITasvibRepository tasvibRepository, ILifePensionRepository lifePensionRepository, IUnitOfWork unitOfWork, ICaseDonorHelpsTasvibRepository caseDonorHelpsTasvibRepository, IMedicalPensionRepository medicalPensionRepository, IMedicalTemporaryRepository medicalTemporaryRepository)
        {
            _tasvibRepository = tasvibRepository;
            _lifePensionRepository = lifePensionRepository;
            _unitOfWork = unitOfWork;
            _caseDonorHelpsTasvibRepository = caseDonorHelpsTasvibRepository;
            _medicalPensionRepository = medicalPensionRepository;
            _medicalTemporaryRepository = medicalTemporaryRepository;
        }

        public async Task<OperationResult<Tasvib>> Handle(TasvibManagerAcceptCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<Tasvib>();
            var tasvib = await _tasvibRepository.FirstOrDefaultWith(x => x.Id == request.Id);
            if (tasvib == null) return operation.Failure("فرم تصویب یافت نشد");
            if (tasvib.ManagerTasvibStatusId != 1) return operation.Failure("فرم تصویب قبلا توسط مدیر تایید شده است");


            var helps = await _caseDonorHelpsTasvibRepository.GetHelpsForManagerTasvib(request.Id);

            try
            {
                await _unitOfWork.ExecuteInTransactionAsync(
                    async ct =>
                    {
                        
                            var groupedHelps = helps.GroupBy(x => x.RequestTypeId);
                            foreach(var group in groupedHelps)
                            {
                                if (group.Key == 1) // مستمری معیشتی 
                                {

                                    var ActiveLifePension = await _lifePensionRepository.CheckCaseLifePension(tasvib.CaseNumber);
                                    if (ActiveLifePension.Count != 0)
                                    {
                                        throw new Exception(
                                    "این پرونده دارای مستمری معیشتی فعال است.");
                                    }


                                    var lifePension = new LifePension
                                    {
                                        TasvibDate = DateTime.Now,
                                        TasvibId = tasvib.Id,
                                        CaseNumber = tasvib.CaseNumber,
                                        MonthlyMoneyAmount = group.Sum(x => x.MoneyAmount),
                                        StartDate = PersianDateHelper.FromGregorianDateTime(
                                            group.First().FromDate.Value
                                        ),

                                        FinishDate = PersianDateHelper.FromGregorianDateTime(
                                            group.First().ToDate.Value
                                        ),
                                        LivePensionStatus = LifePensionStatusEnum.Active,
                                    };
                                    await _lifePensionRepository.CreateNoSave(lifePension);

                                }

                                else if (group.Key == 2) // مستمری درمان
                                {

                                    var medicalPension = new MedicalPension
                                    {
                                        ApproveDate = PersianDateHelper.FromGregorianDateTime(DateTime.Now),
                                        TasvibId = tasvib.Id,
                                        CaseNumber = tasvib.CaseNumber,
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

                                else if (group.Key == 3)
                                {
                                    var medicalTemporary = new MedicalTemporary
                                    {
                                        TasvibId = tasvib.Id,
                                        CaseNumber = tasvib.CaseNumber,
                                        ApproveDate = PersianDateHelper.FromGregorianDateTime(DateTime.Now),
                                        MoneyAmount = group.Select(x => x.MoneyAmount).FirstOrDefault(),
                                        PatientNationalCode = group.SelectMany(x => x.Case.CasePersons.Select(x => x.Person.NationalCode)).FirstOrDefault(),
                                        MedicalCostTypesId = group.Select(x => x.MedicalCostTypesId).FirstOrDefault(),
                                        MedicalTemporaryStatus = ActiveStatusEnum.Active,
                                        MedicalTemporaryPayStatus = PayStatusEnum.WaitingPayment
                                    };
                                    await _medicalTemporaryRepository.CreateNoSave(medicalTemporary);
                                }

                            }
                        
                        tasvib.ManagerTasvibStatusId = request.ManagerTasvibStatusId;
                        tasvib.Case.CaseStageId = 4;
                        await _unitOfWork.SaveChangesAsync(ct);

                    },
                    cancellationToken);

                return operation.Succedded(tasvib);

            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return operation.Failure("خطا در ثبت تایید مدیر در فرم تصویب و کمک های مربوط به آن پرونده. هیچ یک از عملیات ها انجام نمیشوند " + ex.Message);

            }
        }
    }
}
