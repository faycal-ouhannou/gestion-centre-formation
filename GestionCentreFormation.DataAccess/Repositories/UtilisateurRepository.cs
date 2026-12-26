
using GestionCentreFormation.DataAccess.Context;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.DataAccess.Repositories
{
    public class UtilisateurRepository
    {
        private readonly ApplicationDbContext _context;

        public UtilisateurRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Rechercher un utilisateur par son adresse e-mail
        public async Task<Utilisateur?> GetByEmailAsync(string email)
        {
            return await _context.Utilisateurs
                .Include(u => u.Role)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
