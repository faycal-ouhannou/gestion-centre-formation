using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace GestionCentreFormation.Pages.Candidat.Inscriptions
{
    [Authorize(Roles = "Candidat")]
    public class IndexModel : PageModel
    {
        private readonly InscriptionService _inscriptionService;

        public IndexModel(InscriptionService inscriptionService)
        {
            _inscriptionService = inscriptionService;
        }

        public List<Inscription> Inscriptions { get; set; } = new();

        public async Task OnGetAsync()
        {
            var idUtilisateurClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(idUtilisateurClaim, out int idUtilisateur))
            {
                return;
            }

            var candidat = await _inscriptionService
                .GetCandidatByUtilisateurIdAsync(idUtilisateur);

            if (candidat == null)
            {
                return;
            }

            Inscriptions = await _inscriptionService
                .GetInscriptionsByCandidatIdAsync(candidat.IdCandidat);
        }
    }
}