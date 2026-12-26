using MaktabTaha.Application.DTO_s.caseDesc.List;
using MaktabTaha.Application.DTO_s.caseDesc.Search;
using MaktabTaha.Application.DTO_s.caseDesc.Single;
using MaktabTaha.Application.DTO_s.tasvib.CaseHeaderWithTasvibs;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using Microsoft.EntityFrameworkCore;

namespace MaktabTaha.Infrastructure.Repositories
{
    public class CaseRepository : GenericRepository<int, Case>, ICaseRepository
    {
        private readonly ApplicationDbContext _context;
        public CaseRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }



        public async Task<CaseSingleDTO> GetCaseDetails(int id)
        {
            return await (
                from c in _context.CaseBNF.AsNoTracking()
                where c.Id == id

                select new CaseSingleDTO
                {
                    Id = id,
                    CaseNumber = c.CaseNumber,
                    RequestId = c.RequestId,
                    CaseTypeId = c.CaseTypeId,
                    CaseTypeName = c.CaseType.CaseTypeName,
                    PrivatenessStatusId = c.PrivatenessStatusId,
                    PrivatenessStatusName = c.PrivatenessStatus.PrivatenessStatusName,
                    HouseHeadStatusId = c.HouseHeadStatusId,
                    HouseHeadStatusName = c.HouseHeadStatus.Name,
                    ReferrerId = c.ReferrerId,
                    ReferrerName = c.Referrer.Firstname + " " + c.Referrer.Lastname,
                    ProvinceId = c.ProvinceId,
                    ProvinceName = c.Province.ProvinceName,
                    CityId = c.CityId,
                    CityName = c.City.CityName,
                    AddressDesc = c.AddressDesc,
                    PostalCode = c.PostalCode,
                    AreaId = c.AreaId,
                    AreaName = c.Area.AreaName,
                    Latitude = c.Latitude,
                    Longitude = c.Longitude,
                    PhoneNumber = c.PhoneNumber,
                    HomeNumber = c.HomeNumber,
                    AccountName = c.AccountName,
                    BankId = c.BankId,
                    BankName = c.Bank.BankName,
                    BankBranchCode = c.BankBranchCode,
                    BankBranchName = c.BankBranchName,
                    AccountNumber = c.AccountNumber,
                    IBAN = c.IBAN,
                    CardNumber = c.CardNumber,
                    CaseStageId = c.CaseStageId,
                    CaseStageName = c.CaseStage.CaseStageDesc,
                    ActiveStatusName = c.ActiveStatus.ToString(),

                    CaseDetailPersons = c.CasePersons.Select(x => x.Person).Select(x => new CaseDetailPersons
                    {
                        Id = x.Id,
                        NationalCode = x.NationalCode,
                        FirstName = x.FirstName,
                        LastName = x.LastName,
                        NickName = x.NickName,
                        FatherName = x.FatherName,
                        MotherName = x.MotherName,
                        Mobile = x.Mobile,
                        HomeNumber = x.HomeNumber,
                        GenderId = x.GenderId,
                        GenderName = x.Gender.GenderName,
                        BirthDate = x.BirthDate,
                        ShenasnamehNumber = x.ShenasnamehNumber,
                        ShenasnamehSeries = x.ShenasnamehSeries,
                        BirthProvinceId = x.BirthProvinceId,
                        BirthProvinceName = x.BirthProvince.ProvinceName,
                        BirthCityId = x.BirthCityId,
                        BirthCityName = x.BirthCity.CityName,
                        MaritalStatusId = x.MaritalStatusId,
                        MaritalStatusName = x.MaritalStatus.MaritalStatusName,
                        NationalityId = x.NationalityId,
                        NationalityName = x.Nationality.NationalityName,
                        ReligonId = x.ReligonId,
                        ReligonName = x.Religon.ReligonName,
                        JobId = x.JobId,
                        JobName = x.Job.JobName,
                        SkillId = x.SkillId,
                        SkillName = x.Skill.SkillName,
                        Interest = x.Interest,
                        Wish = x.Wish,
                        DependancyStatusId = x.CasePersons.Where(c => c.PersonId == x.Id).Select(x => x.DependancyStatusId).FirstOrDefault(),
                        DependencyStatusName = x.CasePersons.Where(c => c.PersonId == x.Id).Select(x => x.DependancyStatus.DependencyStatusName).FirstOrDefault(),
                        EducationLevelId = x.EducationLevelId,
                        EducationLevelName = x.EducationLevel.EducationLevelName,
                        EducationStatusId = x.EducationStatusId,
                        EducationStatusName = x.EducationStatus.EducationStatusName,
                        AverageScore = x.AverageScore,
                        OrphanStatusId = x.OrphanStatusId,
                        OrphanStatusName = x.OrphanStatus.OrphanStatusName,
                        Income = x.Income,
                        IncomeDesc = x.IncomeDesc,
                        PhysicalStatusId = x.PhysicalStatusId,
                        PhysicalStatusName = x.PhysicalStatus.PhysicalStatusName,
                        SicknessType = x.SicknessType,
                        EmploymentStatusId = x.EmploymentStatusId,
                        EmploymentStatusName = x.EmploymentStatus.EmploymentStatusName,
                        UnemploymentReasonId = x.UnemploymentReasonId,
                        UnemploymentStatusName = x.UnemploymentReason.UnemploymentReasonName,
                        SadatStatusId = x.SadatStatusId,
                        SadatStatusName = x.SadatStatus.CaseTypeName,
                        RelationId = x.CasePersons.Where(c => c.PersonId == x.Id).Select(x => x.RelationId).FirstOrDefault(),
                        RelationName = x.CasePersons.Where(c => c.PersonId == x.Id).Select(x => x.Relation.RelationName).FirstOrDefault()

                    }).ToList()


                }).FirstOrDefaultAsync();
        }




        // فرم نمایش تصویب : اطلاعات هدر فرم و اطلاعات تصویب های انجام شده
        public async Task<CaseHeaderWithTasvibsDTO> GetCaseHeaderWithTasvibs(string caseNumber)
        {


            //    return await _context.CaseBNF
            //                              .AsNoTracking()
            //                              .Where(x => x.CaseNumber == caseNumber)
            //                              .Select(x => new CaseHeaderWithTasvibsDTO
            //                              {
            //                                  CaseNumber = x.CaseNumber,
            //                                  SupervisorFirstName = x.CasePersons
            //                                                                    .Where(x => x.RelationId == 1)
            //                                                                    .Select(x => x.Person.FirstName)
            //                                                                    .FirstOrDefault(),
            //                                  SupervisorLastName = x.CasePersons
            //                                                                    .Where(x => x.RelationId == 1)
            //                                                                    .Select(x => x.Person.LastName)
            //                                                                    .FirstOrDefault(),
            //                                  PrivatenessStatusId = x.PrivatenessStatusId,
            //                                  PrivatenessStatusName = x.PrivatenessStatus.PrivatenessStatusName,
            //                                  CaseStageId = x.CaseStageId,
            //                                  CaseStageName = x.CaseStage.CaseStageDesc,
            //                                  TasvibList = x.Tasvibs.Select(x => new TasvibListDTO
            //                                  {
            //                                      Id = x.Id,
            //                                      TavibDate = x.TasvibDate,
            //                                      CaseNumber = x.CaseNumber,
            //                                      ClientRequestDescription = x.ClientRequestDescription

            //                                  }).ToList()
            //                              })
            //                              .FirstOrDefaultAsync();
            //


            // برای یکبار تولید subquery برای نام و نام خانوادگی سرپرست
            return await (
               from c in _context.CaseBNF.AsNoTracking()
               where c.CaseNumber == caseNumber

               // let برای تعریف متغیر میانی در Linq Query
               let supervisor = c.CasePersons
                                           .Where(x => x.RelationId == 1)
                                           .Select(x => x.Person)

               select (new CaseHeaderWithTasvibsDTO
               {
                   CaseNumber = c.CaseNumber,

                   SupervisorFirstName = supervisor.Select(x => x.FirstName).FirstOrDefault(),
                   SupervisorLastName = supervisor.Select(x => x.LastName).FirstOrDefault(),

                   PrivatenessStatusId = c.PrivatenessStatusId,
                   PrivatenessStatusName = c.PrivatenessStatus.PrivatenessStatusName,

                   CaseStageId = c.CaseStageId,
                   CaseStageName = c.CaseStage.CaseStageDesc,

                   TasvibList = c.Tasvibs.Select(x => new TasvibListDTO
                   {
                       Id = x.Id,
                       TavibDate = x.TasvibDate,
                       CaseNumber = x.CaseNumber,
                       ClientRequestDescription = x.ClientRequestDescription
                   }).ToList()
               })
               ).FirstOrDefaultAsync();
        }


        public async Task<CaseMoshaverehSingleDTO> GetCaseMoshaverehSingle(string caseNumber)
        {
            return await _context.CaseBNF
                                    .AsNoTracking()
                                    .Where(c => c.CaseNumber == caseNumber)
                                    .Select(c => new {
                                        Case = c,
                                        Supervisor = c.CasePersons.Where(x => x.RelationId == 1)
                                                                  .Select(x => x.Person)
                                                                  .SingleOrDefault()
                                    })
                                    .Select(c => new CaseMoshaverehSingleDTO
                                    {
                                        Id = c.Case.Id,
                                        SupervisorId = c.Supervisor.Id,
                                        SupervisorFirstName = c.Supervisor.FirstName,
                                        SupervisorLastName = c.Supervisor.LastName,
                                        SupervisorFullName = c.Supervisor.FirstName + " " + c.Supervisor.LastName,

                                        HouseHeadStatusId = c.Case.HouseHeadStatusId,
                                        HouseHeadStatusName = c.Case.HouseHeadStatus.Name,
                                        CaseStageId = c.Case.CaseStageId,
                                        CaseStageName = c.Case.CaseStage.CaseStageDesc,

                                        CaseNumber = c.Case.CaseNumber,
                                        RequestId = c.Case.RequestId,
                                        CaseTypeId = c.Case.CaseTypeId,
                                        CaseTypeName = c.Case.CaseType.CaseTypeName,
                                        PrivatenessStatusId = c.Case.PrivatenessStatusId,
                                        PrivatenessStatusName = c.Case.PrivatenessStatus.PrivatenessStatusName,

                                        ReferrerId = c.Case.ReferrerId,
                                        ReferrerName = c.Case.Referrer.Firstname + " " + c.Case.Referrer.Lastname,
                                        ProvinceId = c.Case.ProvinceId,
                                        ProvinceName = c.Case.Province.ProvinceName,
                                        CityId = c.Case.CityId,
                                        CityName = c.Case.City.CityName,
                                        AddressDesc = c.Case.AddressDesc,
                                        PostalCode = c.Case.PostalCode,
                                        AreaId = c.Case.AreaId,
                                        AreaName = c.Case.Area.AreaName,
                                        Latitude = c.Case.Latitude,
                                        Longitude = c.Case.Longitude,
                                        PhoneNumber = c.Case.PhoneNumber,
                                        HomeNumber = c.Case.HomeNumber,
                                        AccountName = c.Case.AccountName,
                                        BankId = c.Case.BankId,
                                        BankName = c.Case.Bank.BankName,
                                        BankBranchCode = c.Case.BankBranchCode,
                                        BankBranchName = c.Case.BankBranchName,
                                        AccountNumber = c.Case.AccountNumber,
                                        IBAN = c.Case.IBAN,
                                        CardNumber = c.Case.CardNumber,

                                        ActiveStatusName = c.Case.ActiveStatus.ToString(),

                                        CaseDetailPersons = c.Case.CasePersons.Select(x => x.Person)
                                            .Select(x => new CaseDetailPersons
                                            {
                                                NationalCode = x.NationalCode,
                                                FirstName = x.FirstName,
                                                LastName = x.LastName,
                                                NickName = x.NickName,
                                                FatherName = x.FatherName,
                                                MotherName = x.MotherName,
                                                Mobile = x.Mobile,
                                                HomeNumber = x.HomeNumber,
                                                GenderId = x.GenderId,
                                                GenderName = x.Gender.GenderName,
                                                BirthDate = x.BirthDate,
                                                ShenasnamehNumber = x.ShenasnamehNumber,
                                                ShenasnamehSeries = x.ShenasnamehSeries,
                                                BirthProvinceId = x.BirthProvinceId,
                                                BirthProvinceName = x.BirthProvince.ProvinceName,
                                                BirthCityId = x.BirthCityId,
                                                BirthCityName = x.BirthCity.CityName,
                                                MaritalStatusId = x.MaritalStatusId,
                                                MaritalStatusName = x.MaritalStatus.MaritalStatusName,
                                                NationalityId = x.NationalityId,
                                                NationalityName = x.Nationality.NationalityName,
                                                ReligonId = x.ReligonId,
                                                ReligonName = x.Religon.ReligonName,
                                                JobId = x.JobId,
                                                JobName = x.Job.JobName,
                                                SkillId = x.SkillId,
                                                SkillName = x.Skill.SkillName,
                                                Interest = x.Interest,
                                                Wish = x.Wish,
                                                DependancyStatusId = x.CasePersons.Where(c => c.PersonId == x.Id).Select(x => x.DependancyStatusId).FirstOrDefault(),
                                                DependencyStatusName = x.CasePersons.Where(c => c.PersonId == x.Id).Select(x => x.DependancyStatus.DependencyStatusName).FirstOrDefault(),
                                                EducationLevelId = x.EducationLevelId,
                                                EducationLevelName = x.EducationLevel.EducationLevelName,
                                                EducationStatusId = x.EducationStatusId,
                                                EducationStatusName = x.EducationStatus.EducationStatusName,
                                                AverageScore = x.AverageScore,
                                                OrphanStatusId = x.OrphanStatusId,
                                                OrphanStatusName = x.OrphanStatus.OrphanStatusName,
                                                Income = x.Income,
                                                IncomeDesc = x.IncomeDesc,
                                                PhysicalStatusId = x.PhysicalStatusId,
                                                PhysicalStatusName = x.PhysicalStatus.PhysicalStatusName,
                                                SicknessType = x.SicknessType,
                                                EmploymentStatusId = x.EmploymentStatusId,
                                                EmploymentStatusName = x.EmploymentStatus.EmploymentStatusName,
                                                UnemploymentReasonId = x.UnemploymentReasonId,
                                                UnemploymentStatusName = x.UnemploymentReason.UnemploymentReasonName,
                                                SadatStatusId = x.SadatStatusId,
                                                SadatStatusName = x.SadatStatus.CaseTypeName
                                            }).ToList()
                                    })
                                    .FirstOrDefaultAsync();
        }

        public async Task<List<CaseListDTO>> SearchCaseList(SearchCaseDTO filters)
        {
            var query = _context.CaseBNF
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filters.CaseNumber))
            {
                var caseNumber = filters.CaseNumber.Trim();
                query = query.Where(x => x.CaseNumber != null && x.CaseNumber.Contains(caseNumber));
            }

            if (filters.RequestId.HasValue)
            {
                query = query.Where(x => x.RequestId == filters.RequestId.Value);
            }

            if (filters.FromDate.HasValue)
            {
                var fromDate = filters.FromDate.Value.Date;
                query = query.Where(x => x.CreatedDate >=  fromDate);
            }

            if (filters.ToDate.HasValue)
            {
                var toDate = filters.ToDate.Value.Date.AddDays(1);
                query = query.Where(x => x.CreatedDate < toDate);
            }

            if (!string.IsNullOrEmpty(filters.NationalCode))
            {
                var nationalCode = filters.NationalCode.Trim();
                query = query.Where(x => x.CasePersons
                                            .Any(x => x.Person.NationalCode != null &&
                                                 x.Person.NationalCode.Contains(nationalCode)));
            }

            if (!string.IsNullOrWhiteSpace(filters.SupervisorFirstName))
            {
                var firstName = filters.SupervisorFirstName.Trim();
                query = query.Where(x => x.CasePersons
                                                .Any(x => x.Person.FirstName != null &&
                                                     x.Relation.Id == 1 &&
                                                     x.Person.FirstName.Contains(firstName)));
            }

            if (!string.IsNullOrWhiteSpace(filters.SupervisorLastName))
            {
                var lastName = filters.SupervisorLastName.Trim();
                query = query.Where(x => x.CasePersons
                                                .Any(x => x.Person.LastName != null &&
                                                     x.Relation.Id == 1 &&
                                                     x.Person.LastName.Contains(lastName)));
            }

            if (filters.CaseTypeId.HasValue)
            {
                query = query.Where(x => x.CaseTypeId ==  filters.CaseTypeId.Value);
            }

            if (filters.PrivatenessStatusId.HasValue)
            {
                query = query.Where(x => x.PrivatenessStatusId == filters.PrivatenessStatusId.Value);
            }

            return await query
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new
                {
                    Case = x,
                    Supervisor = x.CasePersons
                                        .Where(x => x.Relation.Id == 1)
                                        .Select(x => x.Person)
                                        .SingleOrDefault()
                })
                .Select(x => new CaseListDTO
                {
                    Id = x.Case.Id,

                    CaseNumber = x.Case.CaseNumber ?? string.Empty,

                    RequestId = x.Case.RequestId,

                    CreatedAt = x.Case.CreatedDate,

                    NationalCode = x.Supervisor.NationalCode ?? string.Empty,

                    SupervisorFirstName = x.Supervisor.FirstName ?? string.Empty,

                    SupervisorLastName = x.Supervisor.LastName ?? string.Empty,

                    HouseHeadStatusId = x.Case.HouseHeadStatusId,
                    HouseHeadStatusName = x.Case.HouseHeadStatus.Name,

                    CaseTypeId = x.Case.CaseTypeId,
                    CaseTypeName = x.Case.CaseType.CaseTypeName,

                    PrivatenessStatusId = x.Case.PrivatenessStatusId,
                    PrivatenessStatusName = x.Case.PrivatenessStatus.PrivatenessStatusName,

                    CaseStageId = x.Case.CaseStageId,
                    CaseStageDesc = x.Case.CaseStage.CaseStageDesc
                }).ToListAsync();
        }
    }
}
