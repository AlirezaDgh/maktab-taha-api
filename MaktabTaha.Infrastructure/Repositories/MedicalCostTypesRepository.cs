using MaktabTaha.Application.Interfaces.Repositories.BaseEntities;
using MaktabTaha.Domain.Entites.BaseEntities;
using Microsoft.EntityFrameworkCore;

namespace MaktabTaha.Infrastructure.Repositories
{
    public class MedicalCostTypesRepository : GenericRepository<int, MedicalCostTypes>, IMedicalCostTypesRepository
    {
        private readonly ApplicationDbContext _context;
        public MedicalCostTypesRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
