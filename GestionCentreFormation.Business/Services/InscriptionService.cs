
using GestionCentreFormation.DataAccess.Entities;
using GestionCentreFormation.DataAccess.Repositories;

namespace GestionCentreFormation.Business.Services
{
    public class InscriptionService
    {
        private readonly InscriptionRepository _inscriptionRepository;

        public InscriptionService(
            InscriptionRepository inscriptionRepository)
        {
            _inscriptionRepository = inscriptionRepository;
        }

        // Soumettre une demande d'inscription
        public async Task<(bool Succes, string Message)>
            SoumettreInscriptionAsync(int idUtilisateur, int idSession)
        {
            // 1. Vérifier l'identifiant de l'utilisateur
            if (idUtilisateur <= 0)
            {
                return (false, "Utilisateur invalide.");
            }

            // 2. Vérifier la session sélectionnée
            if (idSession <= 0)
            {
                return (false, "Veuillez sélectionner une session.");
            }

            // 3. Retrouver le candidat associé au compte connecté
            var candidat =
                await _inscriptionRepository
                    .GetCandidatByUtilisateurIdAsync(idUtilisateur);

            if (candidat == null)
            {
                return (false,
                    "Aucun profil candidat n'est associé à votre compte.");
            }

            // 4. Vérifier que la session existe
            var session =
                await _inscriptionRepository
                    .GetSessionByIdAsync(idSession);

            if (session == null)
            {
                return (false, "La session sélectionnée n'existe pas.");
            }

            // 5. Vérifier que le candidat n'a pas déjà demandé cette session
            bool existe =
                await _inscriptionRepository
                    .ExisteInscriptionAsync(candidat.IdCandidat, idSession);

            if (existe)
            {
                return (false,
                    "Vous avez déjà soumis une demande pour cette session.");
            }

            // 6. Créer la demande d'inscription
            var inscription = new Inscription
            {
                IdCandidat = candidat.IdCandidat,
                IdSession = idSession,
                ReferenceDossier = "INS-" +
                    Guid.NewGuid().ToString("N")[..12].ToUpper(),
                DateDemande = DateTime.Now,
                Statut = "En attente",
                MotifRefus = null
            };

            // 7. Enregistrer la demande
            await _inscriptionRepository.AjouterAsync(inscription);

            return (true,
                "Votre demande d'inscription a été soumise avec succès.");
        }
        // Consulter les sessions disponibles
        public async Task<List<SessionFormation>> GetSessionsDisponiblesAsync()
        {
            return await _inscriptionRepository.GetAllSessionsAsync();
        }
    }
}
