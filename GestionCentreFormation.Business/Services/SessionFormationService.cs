
using GestionCentreFormation.DataAccess.Entities;
using GestionCentreFormation.DataAccess.Repositories;

namespace GestionCentreFormation.Business.Services
{
    public class SessionFormationService
    {
        private readonly SessionFormationRepository _sessionRepository;

        public SessionFormationService(
            SessionFormationRepository sessionRepository)
        {
            _sessionRepository = sessionRepository;
        }

        // Consulter toutes les sessions
        public async Task<List<SessionFormation>> GetAllSessionsAsync()
        {
            return await _sessionRepository.GetAllAsync();
        }

        // Consulter une session
        public async Task<SessionFormation?> GetSessionByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _sessionRepository.GetByIdAsync(id);
        }

        // Récupérer les formations pour le formulaire
        public async Task<List<Formation>> GetFormationsAsync()
        {
            return await _sessionRepository.GetFormationsAsync();
        }

        // Récupérer les formateurs pour le formulaire
        public async Task<List<Utilisateur>> GetFormateursAsync()
        {
            return await _sessionRepository.GetFormateursAsync();
        }

        // Créer une session
        public async Task<(bool Succes, string Message)> AjouterSessionAsync(
            SessionFormation session)
        {
            if (session == null)
                return (false, "Les informations de la session sont obligatoires.");

            if (session.IdFormation <= 0)
                return (false, "Veuillez sélectionner une formation.");

            if (session.IdFormateur <= 0)
                return (false, "Veuillez sélectionner un formateur.");

            if (session.DateDebut == default || session.DateFin == default)
                return (false, "Les dates de début et de fin sont obligatoires.");

            if (session.DateFin.Date < session.DateDebut.Date)
                return (false, "La date de fin doit être postérieure ou égale à la date de début.");

            if (session.CapaciteMax <= 0)
                return (false, "La capacité doit être supérieure à zéro.");

            await _sessionRepository.AjouterAsync(session);

            return (true, "La session a été créée avec succès.");
        }

        // Modifier une session
        public async Task<(bool Succes, string Message)> ModifierSessionAsync(
            SessionFormation session)
        {
            if (session == null)
                return (false, "Les informations de la session sont obligatoires.");

            if (session.IdSession <= 0)
                return (false, "Identifiant de session invalide.");

            var sessionExistante =
                await _sessionRepository.GetByIdAsync(session.IdSession);

            if (sessionExistante == null)
                return (false, "La session demandée n'existe pas.");

            if (session.IdFormation <= 0)
                return (false, "Veuillez sélectionner une formation.");

            if (session.IdFormateur <= 0)
                return (false, "Veuillez sélectionner un formateur.");

            if (session.DateDebut == default || session.DateFin == default)
                return (false, "Les dates sont obligatoires.");

            if (session.DateFin.Date < session.DateDebut.Date)
                return (false, "La date de fin doit être postérieure ou égale à la date de début.");

            if (session.CapaciteMax <= 0)
                return (false, "La capacité doit être supérieure à zéro.");

            sessionExistante.IdFormation = session.IdFormation;
            sessionExistante.IdFormateur = session.IdFormateur;
            sessionExistante.DateDebut = session.DateDebut;
            sessionExistante.DateFin = session.DateFin;
            sessionExistante.CapaciteMax = session.CapaciteMax;

            await _sessionRepository.ModifierAsync(sessionExistante);

            return (true, "La session a été modifiée avec succès.");
        }
        // US14 - Consulter les sessions affectées au formateur
        public async Task<List<SessionFormation>>
            GetSessionsByFormateurIdAsync(int idFormateur)
        {
            if (idFormateur <= 0)
                return new List<SessionFormation>();

            return await _sessionRepository
                .GetSessionsByFormateurIdAsync(idFormateur);
        }
    }
}
