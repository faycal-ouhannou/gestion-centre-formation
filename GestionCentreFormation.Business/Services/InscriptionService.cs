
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
        // US12 - Soumettre une demande d'inscription
        // ==========================================

        public async Task<(bool Succes, string Message)>
            SoumettreInscriptionAsync(
                int idUtilisateur,
                int idFormation,
                string nom,
                string prenom,
                string email)
        {
            if (idUtilisateur <= 0)
                return (false, "Utilisateur invalide.");

            if (idFormation <= 0)
                return (false, "Veuillez sélectionner une formation.");

            if (string.IsNullOrWhiteSpace(nom) ||
                string.IsNullOrWhiteSpace(prenom) ||
                string.IsNullOrWhiteSpace(email))
            {
                return (false, "Veuillez remplir tous les champs.");
            }

            // Retrouver le candidat connecté
            var candidat = await _inscriptionRepository
                .GetCandidatByUtilisateurIdAsync(idUtilisateur);

            if (candidat == null)
                return (false,
                    "Aucun profil candidat n'est associé à votre compte.");

            // Vérifier que la formation existe
            var formation = await _inscriptionRepository
                .GetFormationByIdAsync(idFormation);

            if (formation == null)
                return (false, "La formation sélectionnée n'existe pas.");

            // Vérifier les demandes en double
            bool existe = await _inscriptionRepository
                .ExisteDemandePourFormationAsync(
                    candidat.IdCandidat,
                    idFormation);

            if (existe)
                return (false,
                    "Vous avez déjà soumis une demande pour cette formation.");

            // Mettre à jour les informations du candidat
            candidat.Nom = nom.Trim();
            candidat.Prenom = prenom.Trim();
            candidat.Email = email.Trim();

            await _inscriptionRepository.ModifierCandidatAsync(candidat);

            // Créer la demande sans session
            var inscription = new Inscription
            {
                IdCandidat = candidat.IdCandidat,
                IdFormation = idFormation,
                IdSession = null,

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

        // ==========================================
        // US06 / US12 - Consulter les sessions
        // ==========================================

        public async Task<List<SessionFormation>>
            GetSessionsDisponiblesAsync()
        {
            return await _inscriptionRepository.GetAllSessionsAsync();
        }

        public async Task<List<SessionFormation>>
            GetSessionsByFormationIdAsync(int idFormation)
        {
            if (idFormation <= 0)
                return new List<SessionFormation>();

            return await _inscriptionRepository
                .GetSessionsByFormationIdAsync(idFormation);
        }

        // ==========================================
        // US07 - Consulter les demandes
        // ==========================================

        public async Task<List<Inscription>> GetAllInscriptionsAsync()
        {
            return await _inscriptionRepository.GetAllInscriptionsAsync();
        }

        public async Task<Inscription?> GetInscriptionByIdAsync(
            int idInscription)
        {
            return await _inscriptionRepository
                .GetInscriptionByIdAsync(idInscription);
        }

        // ==========================================
        // US07 / US08 - Valider une inscription
        // ==========================================

        public async Task<(bool Succes, string Message)>
            ValiderInscriptionAsync(int idInscription)
        {
            var inscription = await _inscriptionRepository
                .GetInscriptionByIdAsync(idInscription);

            if (inscription == null)
                return (false, "Demande d'inscription introuvable.");

            if (inscription.Statut != "En attente")
                return (false, "Cette demande a déjà été traitée.");

            if (!inscription.IdSession.HasValue)
                return (false,
                    "Veuillez affecter une session à cette demande avant de l'accepter.");

            if (inscription.IdSession.Value <= 0 ||
                inscription.SessionFormation == null ||
                inscription.SessionFormation.IdFormation != inscription.IdFormation)
            {
                return (false,
                    "La session sélectionnée ne correspond pas à la formation demandée.");
            }

            // US08 - Vérifier la capacité maximale
            int nombreInscriptions = await _inscriptionRepository
                .CompterInscriptionsAccepteesAsync(
                    inscription.IdSession.Value);

            int capaciteMax = inscription.SessionFormation.CapaciteMax;

            if (nombreInscriptions >= capaciteMax)
                return (false,
                    "Impossible d'accepter cette demande : la session a atteint sa capacité maximale.");

            inscription.Statut = "Acceptée";
            inscription.MotifRefus = null;

            await _inscriptionRepository.ModifierAsync(inscription);

            return (true, "La demande d'inscription a été acceptée.");
        }

        // ==========================================
        // US07 / US15 - Refuser une inscription
        // ==========================================

        public async Task<(bool Succes, string Message)>
            RefuserInscriptionAsync(int idInscription, string motifRefus)
        {
            if (string.IsNullOrWhiteSpace(motifRefus))
                return (false, "Veuillez saisir le motif du refus.");

            var inscription = await _inscriptionRepository
                .GetInscriptionByIdAsync(idInscription);

            if (inscription == null)
                return (false, "Demande d'inscription introuvable.");

            if (inscription.Statut != "En attente")
                return (false, "Cette demande a déjà été traitée.");

            inscription.Statut = "Refusée";
            inscription.MotifRefus = motifRefus.Trim();

            await _inscriptionRepository.ModifierAsync(inscription);

            return (true, "La demande d'inscription a été refusée.");
        }

        // ==========================================
        // US09 - Consulter les demandes du candidat
        // ==========================================

        public async Task<List<Inscription>>
            GetInscriptionsByCandidatIdAsync(int idCandidat)
        {
            if (idCandidat <= 0)
                return new List<Inscription>();

            return await _inscriptionRepository
                .GetInscriptionsByCandidatIdAsync(idCandidat);
        }

        public async Task<Candidat?> GetCandidatByUtilisateurIdAsync(
            int idUtilisateur)
        {
            if (idUtilisateur <= 0)
                return null;

            return await _inscriptionRepository
                .GetCandidatByUtilisateurIdAsync(idUtilisateur);
        }

        // ==========================================
        // US12 - Affecter une session à une demande
        // ==========================================

        public async Task<(bool Succes, string Message)> AffecterSessionAsync(
            int idInscription,
            int idSession)
        {
            if (idInscription <= 0 || idSession <= 0)
                return (false, "Identifiants invalides.");

            var inscription = await _inscriptionRepository
                .GetInscriptionByIdAsync(idInscription);

            if (inscription == null)
                return (false, "Demande d'inscription introuvable.");

            if (inscription.Statut != "En attente")
                return (false, "Cette demande a déjà été traitée.");

            var session = await _inscriptionRepository
                .GetSessionByIdAsync(idSession);

            if (session == null)
                return (false, "La session sélectionnée n'existe pas.");

            if (session.IdFormation != inscription.IdFormation)
                return (false,
                    "Cette session ne correspond pas à la formation demandée.");

            inscription.IdSession = idSession;

            await _inscriptionRepository.ModifierAsync(inscription);

            return (true, "La session a été affectée avec succès.");
        }

        // ==========================================
        // US12 - Récupérer une formation
        // ==========================================

        public async Task<Formation?> GetFormationByIdAsync(int idFormation)
        {
            if (idFormation <= 0)
                return null;

            return await _inscriptionRepository
                .GetFormationByIdAsync(idFormation);
        }
        // ==========================================
        // US13 - Consulter les participants d'une session
        // ==========================================

        public async Task<List<Inscription>>
            GetParticipantsBySessionIdAsync(int idSession)
        {
            if (idSession <= 0)
                return new List<Inscription>();

            return await _inscriptionRepository
                .GetParticipantsBySessionIdAsync(idSession);
        }
        // US13 - Consulter les participants des sessions d'un formateur
        public async Task<List<Inscription>>
            GetParticipantsByFormateurIdAsync(int idFormateur)
        {
            if (idFormateur <= 0)
                return new List<Inscription>();

            return await _inscriptionRepository
                .GetParticipantsByFormateurIdAsync(idFormateur);
        }
    }
}
