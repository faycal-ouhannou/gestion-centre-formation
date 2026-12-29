
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Candidat.Formations
{
    [Authorize(Roles = "Candidat")]
    public class IndexModel : PageModel
    {
        private readonly FormationService _formationService;

        public IndexModel(FormationService formationService)
        {
            _formationService = formationService;
        }

        // Liste des formations disponibles
        public List<Formation> Formations { get; set; } = new();

        // Charger le catalogue
        public async Task OnGetAsync()
        {
            Formations = await _formationService
                .GetAllFormationsAsync();
        }
    }
}
