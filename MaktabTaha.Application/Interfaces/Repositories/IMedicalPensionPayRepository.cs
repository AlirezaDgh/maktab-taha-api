using MaktabTaha.Application.DTO_s.lifePensionPay.List;
using MaktabTaha.Application.DTO_s.lifePensionPay.Search;
using MaktabTaha.Application.DTO_s.medicalPension.Search;
using MaktabTaha.Application.DTO_s.medicalPensionPay.List;
using MaktabTaha.Application.DTO_s.medicalPensionPay.Search;
using MaktabTaha.Domain.Entites;

namespace MaktabTaha.Application.Interfaces.Repositories
{
    public interface IMedicalPensionPayRepository : IGenericRepository<int, MedicalPensionPay>
    {
        Task<List<MedicalPensionPay>> GetMedicalPensionPaysForNotPaid(int medicalPensionId);
        Task<List<ListMedicalPensionPayDTO>> GetMedicalPensionPayList(SearchMedicalPensionPayDTO Filters);

    }
}
