
using GestionCentreFormation.DataAccess.Entities;
using GestionCentreFormation.DataAccess.Repositories;

namespace GestionCentreFormation.Business.Services
{
    public class FormationService
    {
        private readonly FormationRepository _formationRepository;

        public FormationService(FormationRepository formationRepository)
        {
            _formationRepository = formationRepository;
        }

        // Récupérer toutes les formations
        public async Task<List<Formation>> GetAllFormationsAsync()
        {
            return await _formationRepository.GetAllAsync();
        }

        // Récupérer une formation par son identifiant
        public async Task<Formation?> GetFormationByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _formationRepository.GetByIdAsync(id);
        }

        // Ajouter une nouvelle formation
        public async Task<(bool Succes, string Message)> AjouterFormationAsync(
            Formation formation)
        {
            if (formation == null)
                return (false, "Les informations de la formation sont obligatoires.");

            if (string.IsNullOrWhiteSpace(formation.Code))
                return (false, "Le code de la formation est obligatoire.");

            if (string.IsNullOrWhiteSpace(formation.Intitule))
                return (false, "L'intitulé de la formation est obligatoire.");

            if (formation.Duree <= 0)
                return (false, "La durée doit être supérieure à zéro.");

            if (formation.Tarif < 0)
                return (false, "Le tarif ne peut pas être négatif.");

            formation.Code = formation.Code.Trim();
            formation.Intitule = formation.Intitule.Trim();

            if (await _formationRepository.CodeExisteAsync(formation.Code))
                return (false, "Ce code de formation existe déjà.");

            await _formationRepository.AjouterAsync(formation);

            return (true, "La formation a été ajoutée avec succès.");
        }

        // Modifier une formation existante
        public async Task<(bool Succes, string Message)> ModifierFormationAsync(
            Formation formation)
        {
            if (formation == null)
                return (false, "Les informations de la formation sont obligatoires.");

            if (formation.IdFormation <= 0)
                return (false, "Identifiant de formation invalide.");

            var formationExistante =
                await _formationRepository.GetByIdAsync(formation.IdFormation);

            if (formationExistante == null)
                return (false, "La formation demandée n'existe pas.");

            if (string.IsNullOrWhiteSpace(formation.Code))
                return (false, "Le code de la formation est obligatoire.");

            if (string.IsNullOrWhiteSpace(formation.Intitule))
                return (false, "L'intitulé de la formation est obligatoire.");

            if (formation.Duree <= 0)
                return (false, "La durée doit être supérieure à zéro.");

            if (formation.Tarif < 0)
                return (false, "Le tarif ne peut pas être négatif.");

            formation.Code = formation.Code.Trim();
            formation.Intitule = formation.Intitule.Trim();

            if (!string.Equals(formationExistante.Code, formation.Code,
                StringComparison.OrdinalIgnoreCase))
            {
                if (await _formationRepository.CodeExisteAsync(formation.Code))
                    return (false, "Ce code est déjà utilisé par une autre formation.");
            }

            await _formationRepository.ModifierAsync(formation);

            return (true, "La formation a été modifiée avec succès.");
        }

    }
}
