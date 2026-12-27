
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

        // Vérifier si le code existe déjà
        public async Task<bool> CodeExisteAsync(string code)
        {
            return await _context.Formations
                .AnyAsync(f => f.Code == code);
        }

        // Ajouter une nouvelle formation
        public async Task AjouterAsync(Formation formation)
        {
            await _context.Formations.AddAsync(formation);
            await _context.SaveChangesAsync();
        }
        // Modifier une formation existante
        public async Task ModifierAsync(Formation formation)
        {
            _context.Formations.Update(formation);
            await _context.SaveChangesAsync();
        }
    }
}
