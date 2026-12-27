
using GestionCentreFormation.DataAccess.Context;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.DataAccess.Repositories
{
    public class InscriptionRepository
    {
        private readonly ApplicationDbContext _context;

        public InscriptionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Retrouver le candidat associé au compte connecté
        public async Task<Candidat?> GetCandidatByUtilisateurIdAsync(
            int idUtilisateur)
        {
            return await _context.Candidats
                .FirstOrDefaultAsync(c => c.IdUtilisateur == idUtilisateur);
        }

        // Vérifier que la session existe
        public async Task<SessionFormation?> GetSessionByIdAsync(
            int idSession)
        {
            return await _context.SessionsFormation
                .Include(s => s.Formation)
                .FirstOrDefaultAsync(s => s.IdSession == idSession);
        }

        // Vérifier si le candidat est déjà inscrit à cette session
        public async Task<bool> ExisteInscriptionAsync(
            int idCandidat,
            int idSession)
        {
            return await _context.Inscriptions
                .AnyAsync(i =>
                    i.IdCandidat == idCandidat &&
                    i.IdSession == idSession);
        }

        // Enregistrer une demande d'inscription
        public async Task AjouterAsync(Inscription inscription)
        {
            await _context.Inscriptions.AddAsync(inscription);
            await _context.SaveChangesAsync();
        }

        // Récupérer les sessions disponibles
        public async Task<List<SessionFormation>> GetAllSessionsAsync()
        {
            return await _context.SessionsFormation
                .Include(s => s.Formation)
                .Include(s => s.Formateur)
                .Where(s => s.DateFin >= DateTime.Today)
                .OrderBy(s => s.DateDebut)
                .ToListAsync();
        }

    }
}
