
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

        // Consulter le catalogue des formations
        public async Task<List<Formation>> GetAllFormationsAsync()
        {
            return await _formationRepository.GetAllAsync();
        }

        // Consulter une formation par son identifiant
        public async Task<Formation?> GetFormationByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _formationRepository.GetByIdAsync(id);
        }
    }
}
