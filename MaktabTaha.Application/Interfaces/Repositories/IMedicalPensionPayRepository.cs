using MaktabTaha.Domain.Entites;

namespace MaktabTaha.Application.Interfaces.Repositories
{
    public interface IMedicalPensionPayRepository : IGenericRepository<int, MedicalPensionPay>
    {
        Task<List<MedicalPensionPay>> GetMedicalPensionPaysForNotPaid(int medicalPensionId);

    }
}
