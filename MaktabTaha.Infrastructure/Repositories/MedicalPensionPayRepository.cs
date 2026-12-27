using MaktabTaha.Application.DTO_s.medicalPensionPay.List;
using MaktabTaha.Application.DTO_s.medicalPensionPay.Search;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using Microsoft.EntityFrameworkCore;

namespace MaktabTaha.Infrastructure.Repositories
{
    public class MedicalPensionPayRepository : GenericRepository<int, MedicalPensionPay>, IMedicalPensionPayRepository
    {
        private readonly ApplicationDbContext _context;
        public MedicalPensionPayRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<ListMedicalPensionPayDTO>> GetMedicalPensionPayList(SearchMedicalPensionPayDTO Filters)
        {
            var query = _context.MedicalPension
                .Where(x => x.MedicalPensionStatus == ActiveStatusEnum.Active)
                .AsNoTracking();


            if (Filters.CaseNumberFrom != null)
            {
                query = query.Where(x => x.CaseNumber != null &&
                                    Convert.ToInt32(x.CaseNumber) >= Filters.CaseNumberFrom);
            }

            if (Filters.CaseNumberTo != null)
            {
                query = query.Where(x => x.CaseNumber != null &&
                                    Filters.CaseNumberTo >= Convert.ToInt32(x.CaseNumber));
            }



            var stage = $"{Filters.Year:0000}/{Filters.Month:00}";

            query = query.Where(x =>
                string.Compare(x.StartDate.Substring(0, 7), stage) <= 0 &&
                string.Compare(x.FinishDate.Substring(0, 7), stage) >= 0
            );


            return query
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new
                {
                    MedicalPension = x,
                    Supervisor = x.Case.CasePersons
                        .Where(p => p.RelationId == 1)
                        .Select(p => p.Person)
                        .SingleOrDefault()
                })
                .AsEnumerable()
                .Select(x =>
                {

                    return new ListMedicalPensionPayDTO
                    {
                        CaseNumber = x.MedicalPension.CaseNumber,
                        SupervisorFirstName = x.Supervisor.FirstName,
                        SupervisorLastName = x.Supervisor.LastName,
                        SupervisorFullName = x.Supervisor.FirstName + " " + x.Supervisor.LastName,
                        Money = x.MedicalPension.MonthlyMoneyAmount,
                        Year = Filters.Year,
                        Month = Filters.Month,
                        Stage = Filters.Year * 100 + Filters.Month,
                        MedicalCostTypesId = x.MedicalPension.MedicalCostTypesId,
                        MedicalCostTypesName = x.MedicalPension.MedicalCostTypes.MedicalCostTypesName
                        
                    };
                })
                .ToList();
        }

        public async Task<List<MedicalPensionPay>> GetMedicalPensionPaysForNotPaid(int medicalPensionId)
        {
            return await _context.MedicalPensionPay.Where(x => x.MedicalPensionId == medicalPensionId).ToListAsync();
        }
    }
}
