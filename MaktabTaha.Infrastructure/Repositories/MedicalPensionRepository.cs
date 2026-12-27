using MaktabTaha.Application.DTO_s.medicalPension.List;
using MaktabTaha.Application.DTO_s.medicalPension.Search;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Common;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using Microsoft.EntityFrameworkCore;

namespace MaktabTaha.Infrastructure.Repositories
{
    public class MedicalPensionRepository : GenericRepository<int, MedicalPension>, IMedicalPensionRepository
    {
        private readonly ApplicationDbContext _context;
        public MedicalPensionRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<MedicalPension>> CheckCaseMedicalPension(string caseNumber)
        {
            return await _context.MedicalPension
                .Where(x => x.CaseNumber == caseNumber && x.MedicalPensionStatus == ActiveStatusEnum.Active)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<ListMedicalPensionDTO>> GetMedicalPensionList(SearchMedicalPensionDTO Filters)
        {
            var query = _context.MedicalPension
                .Where(x => x.IsActive == true)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(Filters.CaseNumber))
            {
                var caseNumber = Filters.CaseNumber.Trim();
                query = query.Where(x => x.CaseNumber != null &&
                                    x.CaseNumber.Contains(caseNumber));
            }

            if (Filters.MedicalPensionStatusEnum.HasValue)
            {
                query = query.Where(x => x.MedicalPensionStatus != null &&
                                    x.MedicalPensionStatus == Filters.MedicalPensionStatusEnum.Value);
            }


            if (!string.IsNullOrWhiteSpace(Filters.StartDate))
            {
                var startDate = PersianDateHelper.Normalize(Filters.StartDate);

                query = query.Where(x =>
                    PersianDateHelper.Compare(x.StartDate, startDate) >= 0);
            }

            if (!string.IsNullOrWhiteSpace(Filters.FinishDate))
            {
                var finishDate = PersianDateHelper.Normalize(Filters.FinishDate);

                query = query.Where(x =>
                    PersianDateHelper.Compare(x.FinishDate, finishDate) <= 0);
            }

           
            return await query
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new
                {
                    MedicalPension = x,
                    Supervisor = x.Case.CasePersons
                                                .Where(x => x.RelationId == 1)
                                                .Select(x => x.Person)
                                                .SingleOrDefault()
                })
                .Select(x => new ListMedicalPensionDTO
                {
                    CaseNumber = x.MedicalPension.CaseNumber,
                    SupervisorFirstName = x.Supervisor.FirstName,
                    SupervisorLastName = x.Supervisor.LastName,
                    SupervisorFullName = x.Supervisor.FirstName + " " + x.Supervisor.LastName,
                    MedicalPensionMoney = x.MedicalPension.MonthlyMoneyAmount,
                    ApproveDate = x.MedicalPension.ApproveDate,
                    StartDate = x.MedicalPension.StartDate,
                    FinishDate = x.MedicalPension.FinishDate,
                    MedicalPensionStatus = x.MedicalPension.MedicalPensionStatus == null
                    ? null
                    : x.MedicalPension.MedicalPensionStatus == ActiveStatusEnum.Active
                        ? "فعال"
                        : "غیر فعال",
                    MedicalCostTypesId = x.MedicalPension.MedicalCostTypesId,
                    MedicalCostTypesName = x.MedicalPension.MedicalCostTypes.MedicalCostTypesName

                }).ToListAsync();
        }
    }
}
