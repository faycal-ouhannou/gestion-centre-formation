
using GestionCentreFormation.DataAccess.Context;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.DataAccess.Repositories
{
    public class SessionFormationRepository
    {
        private readonly ApplicationDbContext _context;

        public SessionFormationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Consulter toutes les sessions
        public async Task<List<SessionFormation>> GetAllAsync()
        {
            return await _context.SessionsFormation
                .Include(s => s.Formation)
                .Include(s => s.Formateur)
                .OrderBy(s => s.DateDebut)
                .ToListAsync();
        }

        // Consulter une session par son identifiant
        public async Task<SessionFormation?> GetByIdAsync(int id)
        {
            return await _context.SessionsFormation
                .Include(s => s.Formation)
                .Include(s => s.Formateur)
                .FirstOrDefaultAsync(s => s.IdSession == id);
        }

        // Ajouter une session
        public async Task AjouterAsync(SessionFormation session)
        {
            await _context.SessionsFormation.AddAsync(session);
            await _context.SaveChangesAsync();
        }

        // Modifier une session
        public async Task ModifierAsync(SessionFormation session)
        {
            _context.SessionsFormation.Update(session);
            await _context.SaveChangesAsync();
        }

        // Récupérer toutes les formations disponibles
        public async Task<List<Formation>> GetFormationsAsync()
        {
            return await _context.Formations
                .OrderBy(f => f.Intitule)
                .ToListAsync();
        }

        // Récupérer les comptes actifs ayant le rôle Formateur
        public async Task<List<Utilisateur>> GetFormateursAsync()
        {
            return await _context.Utilisateurs
                .Include(u => u.Role)
                .Where(u => u.Role.NomRole == "Formateur" && u.EstActif)
                .OrderBy(u => u.Nom)
                .ToListAsync();
        }
        // US14 - Consulter les sessions affectées à un formateur
        public async Task<List<SessionFormation>>
            GetSessionsByFormateurIdAsync(int idFormateur)
        {
            return await _context.SessionsFormation
                .Include(s => s.Formation)
                .Include(s => s.Formateur)
                .Where(s => s.IdFormateur == idFormateur)
                .OrderBy(s => s.DateDebut)
                .ToListAsync();
        }
    }
}
