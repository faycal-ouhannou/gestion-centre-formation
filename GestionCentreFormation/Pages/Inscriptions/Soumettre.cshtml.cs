
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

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

        public async Task OnGetAsync()
        {
            Sessions = await _inscriptionService
                .GetSessionsDisponiblesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Récupérer l'identifiant du candidat connecté
            var idUtilisateurClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateurClaim, out int idUtilisateur))
            {
                return Forbid();
            }

            // Soumettre la demande
            var resultat = await _inscriptionService
                .SoumettreInscriptionAsync(idUtilisateur, IdSession);

            // Recharger les sessions
            Sessions = await _inscriptionService
                .GetSessionsDisponiblesAsync();

            if (!resultat.Succes)
            {
                MessageErreur = resultat.Message;
                return Page();
            }

            MessageSucces = resultat.Message;
            return Page();
        }
    }
}
