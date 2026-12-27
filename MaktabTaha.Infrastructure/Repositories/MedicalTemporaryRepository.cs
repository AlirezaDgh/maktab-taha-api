using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using Microsoft.EntityFrameworkCore;

namespace MaktabTaha.Infrastructure.Repositories
{
    public class MedicalTemporaryRepository : GenericRepository<int, MedicalTemporary>, IMedicalTemporaryRepository
    {
        private readonly ApplicationDbContext _context;
        public MedicalTemporaryRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
