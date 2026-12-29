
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

        // ==========================================
        // US06 - Soumettre une demande d'inscription
        // ==========================================

        public async Task<(bool Succes, string Message)>
            SoumettreInscriptionAsync(int idUtilisateur, int idSession)
        {
            if (idUtilisateur <= 0)
            {
                return (false, "Utilisateur invalide.");
            }

            if (idSession <= 0)
            {
                return (false, "Veuillez sélectionner une session.");
            }

            // Retrouver le candidat connecté
            var candidat =
                await _inscriptionRepository
                    .GetCandidatByUtilisateurIdAsync(idUtilisateur);

            if (candidat == null)
            {
                return (false,
                    "Aucun profil candidat n'est associé à votre compte.");
            }

            // Vérifier la session
            var session =
                await _inscriptionRepository
                    .GetSessionByIdAsync(idSession);

            if (session == null)
            {
                return (false, "La session sélectionnée n'existe pas.");
            }

            // Vérifier les doublons
            bool existe =
                await _inscriptionRepository
                    .ExisteInscriptionAsync(candidat.IdCandidat, idSession);

            if (existe)
            {
                return (false,
                    "Vous avez déjà soumis une demande pour cette session.");
            }

            // Créer la demande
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

            await _inscriptionRepository.AjouterAsync(inscription);

            return (true,
                "Votre demande d'inscription a été soumise avec succès.");
        }

        // Consulter les sessions disponibles
        public async Task<List<SessionFormation>> GetSessionsDisponiblesAsync()
        {
            return await _inscriptionRepository.GetAllSessionsAsync();
        }


        // ==========================================
        // US07 - Consulter et traiter les demandes
        // ==========================================

        // Consulter toutes les demandes
        public async Task<List<Inscription>> GetAllInscriptionsAsync()
        {
            return await _inscriptionRepository.GetAllInscriptionsAsync();
        }

        // Consulter une demande par son identifiant
        public async Task<Inscription?> GetInscriptionByIdAsync(int idInscription)
        {
            return await _inscriptionRepository.GetInscriptionByIdAsync(idInscription);
        }

        // Accepter une demande avec contrôle de capacité (US07 + US08)
        public async Task<(bool Succes, string Message)> ValiderInscriptionAsync(
            int idInscription)
        {
            // Récupérer la demande
            var inscription = await _inscriptionRepository
                .GetInscriptionByIdAsync(idInscription);

            if (inscription == null)
            {
                return (false, "Demande d'inscription introuvable.");
            }

            // Vérifier le statut
            if (inscription.Statut != "En attente")
            {
                return (false, "Cette demande a déjà été traitée.");
            }

            // US08 : compter les inscriptions déjà acceptées
            int nombreInscriptions =
                await _inscriptionRepository
                    .CompterInscriptionsAccepteesAsync(inscription.IdSession);

            // Récupérer la capacité maximale
            int capaciteMax = inscription.SessionFormation.CapaciteMax;

            // Vérifier la disponibilité des places
            if (nombreInscriptions >= capaciteMax)
            {
                return (false,
                    "Impossible d'accepter cette demande : la session a atteint sa capacité maximale.");
            }

            // Accepter la demande
            inscription.Statut = "Acceptée";
            inscription.MotifRefus = null;

            await _inscriptionRepository.ModifierAsync(inscription);

            return (true, "La demande d'inscription a été acceptée.");
        }

        // Refuser une demande
        public async Task<(bool Succes, string Message)> RefuserInscriptionAsync(
            int idInscription,
            string motifRefus)
        {
            if (string.IsNullOrWhiteSpace(motifRefus))
            {
                return (false, "Veuillez saisir le motif du refus.");
            }

            var inscription = await _inscriptionRepository
                .GetInscriptionByIdAsync(idInscription);

            if (inscription == null)
            {
                return (false, "Demande d'inscription introuvable.");
            }

            if (inscription.Statut != "En attente")
            {
                return (false, "Cette demande a déjà été traitée.");
            }

            inscription.Statut = "Refusée";
            inscription.MotifRefus = motifRefus.Trim();

            await _inscriptionRepository.ModifierAsync(inscription);

            return (true, "La demande d'inscription a été refusée.");
        }
        // ==========================================
        // US09 - Consulter les demandes du candidat
        // ==========================================

        public async Task<List<Inscription>> GetInscriptionsByCandidatIdAsync(
            int idCandidat)
        {
            if (idCandidat <= 0)
            {
                return new List<Inscription>();
            }

            return await _inscriptionRepository
                .GetInscriptionsByCandidatIdAsync(idCandidat);
        }
        public async Task<Candidat?> GetCandidatByUtilisateurIdAsync(
    int idUtilisateur)
        {
            return await _inscriptionRepository
                .GetCandidatByUtilisateurIdAsync(idUtilisateur);
        }
    }
}
