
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

        // Liste des demandes affichées
        public List<Inscription> Inscriptions { get; set; } = new();

        // Filtre sélectionné
        public string? StatutFiltre { get; set; }

        // Message de confirmation
        public string? MessageSucces { get; set; }

        public async Task OnGetAsync(string? statut)
        {
            // Récupérer toutes les demandes
            var toutesLesInscriptions = await _inscriptionService
                .GetAllInscriptionsAsync();

            // Enregistrer le filtre sélectionné
            StatutFiltre = statut;

            // Filtrer les demandes selon leur statut
            if (!string.IsNullOrWhiteSpace(statut))
            {
                Inscriptions = toutesLesInscriptions
                    .Where(i => i.Statut == statut)
                    .ToList();
            }
            else
            {
                Inscriptions = toutesLesInscriptions;
            }

            // Récupérer le message de confirmation
            MessageSucces = TempData["MessageSucces"] as string;
        }
    }
}
