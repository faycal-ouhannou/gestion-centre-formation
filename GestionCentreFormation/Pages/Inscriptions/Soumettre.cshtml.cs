
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Inscriptions
{
    [Authorize(Roles = "Candidat")]
    public class SoumettreModel : PageModel
    {
        private readonly InscriptionService _inscriptionService;

        public SoumettreModel(InscriptionService inscriptionService)
        {
            _inscriptionService = inscriptionService;
        }

        [BindProperty]
        public int IdSession { get; set; }

        public List<SessionFormation> Sessions { get; set; } = new();

        public string? MessageSucces { get; set; }

        public string? MessageErreur { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            Sessions = await _inscriptionService
                .GetSessionsDisponiblesAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Sessions = await _inscriptionService
                .GetSessionsDisponiblesAsync();

            if (IdSession <= 0)
            {
                MessageErreur = "Veuillez sélectionner une session.";
                return Page();
            }

            // Retrouver la session sélectionnée
            var session = Sessions.FirstOrDefault(
                s => s.IdSession == IdSession
            );

            if (session == null)
            {
                MessageErreur = "La session sélectionnée est introuvable.";
                return Page();
            }

            // Rediriger vers le nouveau formulaire US12
            return RedirectToPage(
                "/Candidat/Inscriptions/Demander",
                new { idFormation = session.IdFormation }
            );
        }
    }
}
