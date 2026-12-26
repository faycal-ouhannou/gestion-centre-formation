
using GestionCentreFormation.DataAccess.Context;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.DataAccess.Repositories
{
    public class FormationRepository
    {
        private readonly ApplicationDbContext _context;

        public FormationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Récupérer toutes les formations
        public async Task<List<Formation>> GetAllAsync()
        {
            return await _context.Formations
                .AsNoTracking()
                .OrderBy(f => f.Intitule)
                .ToListAsync();
        }

        // Récupérer une formation par son identifiant
        public async Task<Formation?> GetByIdAsync(int id)
        {
            return await _context.Formations
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.IdFormation == id);
        }
    }
}
