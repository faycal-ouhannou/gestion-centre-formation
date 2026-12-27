
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Responsable.Inscriptions
{
    [Authorize(Roles = "Responsable")]
    public class IndexModel : PageModel
    {
        private readonly InscriptionService _inscriptionService;

        public IndexModel(InscriptionService inscriptionService)
        {
            _inscriptionService = inscriptionService;
        }

        // Liste de toutes les demandes
        public List<Inscription> Inscriptions { get; set; } = new();

        // Nombre total de demandes
        public int TotalDemandes => Inscriptions.Count;

        // Message de confirmation
        public string? MessageSucces { get; set; }

        // Charger les demandes
        public async Task OnGetAsync()
        {
            Inscriptions = await _inscriptionService
                .GetAllInscriptionsAsync();

            MessageSucces = TempData["MessageSucces"] as string;
        }
    }
}
