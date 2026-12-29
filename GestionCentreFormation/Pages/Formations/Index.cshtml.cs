
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace GestionCentreFormation.Pages.Formations
{
    [Authorize(Roles = "Responsable")]
    public class IndexModel : PageModel
    {
        private readonly FormationService _formationService;

        public IndexModel(FormationService formationService)
        {
            _formationService = formationService;
        }

        public List<Formation> Formations { get; set; } = new();

        public string? MessageSucces { get; set; }

        public async Task OnGetAsync()
        {
            // Récupérer toutes les formations
            Formations = await _formationService.GetAllFormationsAsync();

            // Récupérer le message de succès
            MessageSucces = TempData["MessageSucces"] as string;
        }
    }
}
