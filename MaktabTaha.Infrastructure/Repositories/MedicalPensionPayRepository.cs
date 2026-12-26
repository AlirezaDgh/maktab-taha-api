using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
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

        public async Task<List<MedicalPensionPay>> GetMedicalPensionPaysForNotPaid(int medicalPensionId)
        {
            return await _context.MedicalPensionPay.Where(x => x.MedicalPensionId == medicalPensionId).ToListAsync();
        }
    }
}
