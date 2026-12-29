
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

        // US06 - Retrouver le candidat associé au compte connecté
        public async Task<Candidat?> GetCandidatByUtilisateurIdAsync(
            int idUtilisateur)
        {
            return await _context.Candidats
                .FirstOrDefaultAsync(c => c.IdUtilisateur == idUtilisateur);
        }

        // US06 - Vérifier que la session existe
        public async Task<SessionFormation?> GetSessionByIdAsync(
            int idSession)
        {
            return await _context.SessionsFormation
                .Include(s => s.Formation)
                .FirstOrDefaultAsync(s => s.IdSession == idSession);
        }

        // US06 - Vérifier les demandes en double
        public async Task<bool> ExisteInscriptionAsync(
            int idCandidat, int idSession)
        {
            return await _context.Inscriptions
                .AnyAsync(i =>
                    i.IdCandidat == idCandidat &&
                    i.IdSession == idSession);
        }

        // US06 - Enregistrer une demande
        public async Task AjouterAsync(Inscription inscription)
        {
            await _context.Inscriptions.AddAsync(inscription);
            await _context.SaveChangesAsync();
        }

        // US06 - Récupérer les sessions disponibles
        public async Task<List<SessionFormation>> GetAllSessionsAsync()
        {
            return await _context.SessionsFormation
                .Include(s => s.Formation)
                .Include(s => s.Formateur)
                .Where(s => s.DateFin >= DateTime.Today)
                .OrderBy(s => s.DateDebut)
                .ToListAsync();
        }

        // US07 - Récupérer toutes les demandes
        public async Task<List<Inscription>> GetAllInscriptionsAsync()
        {
            return await _context.Inscriptions
                .Include(i => i.Candidat)
                .Include(i => i.SessionFormation)
                    .ThenInclude(s => s.Formation)
                .Include(i => i.SessionFormation)
                    .ThenInclude(s => s.Formateur)
                .OrderByDescending(i => i.DateDemande)
                .ToListAsync();
        }

        // US07 - Récupérer une demande par son identifiant
        public async Task<Inscription?> GetInscriptionByIdAsync(
            int idInscription)
        {
            return await _context.Inscriptions
                .Include(i => i.Candidat)
                .Include(i => i.SessionFormation)
                    .ThenInclude(s => s.Formation)
                .Include(i => i.SessionFormation)
                    .ThenInclude(s => s.Formateur)
                .FirstOrDefaultAsync(i => i.IdInscription == idInscription);
        }

        // US07 - Modifier une demande
        public async Task ModifierAsync(Inscription inscription)
        {
            _context.Inscriptions.Update(inscription);
            await _context.SaveChangesAsync();
        }

        // US08 - Compter les inscriptions acceptées
        public async Task<int> CompterInscriptionsAccepteesAsync(
            int idSession)
        {
            return await _context.Inscriptions
                .CountAsync(i =>
                    i.IdSession == idSession &&
                    i.Statut == "Acceptée");
        }
        // US09 - Consulter les demandes du candidat connecté
        public async Task<List<Inscription>> GetInscriptionsByCandidatIdAsync(
            int idCandidat)
        {
            return await _context.Inscriptions
                .Include(i => i.Candidat)
                .Include(i => i.SessionFormation)
                    .ThenInclude(s => s.Formation)
                .Include(i => i.SessionFormation)
                    .ThenInclude(s => s.Formateur)
                .Where(i => i.IdCandidat == idCandidat)
                .OrderByDescending(i => i.DateDemande)
                .ToListAsync();
        }// US09 - Consulter les demandes du candidat connecté
      
    }
}
