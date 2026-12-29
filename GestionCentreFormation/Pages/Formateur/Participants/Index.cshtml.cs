
using System.Security.Claims;
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Formateur.Participants
{
    [Authorize(Roles = "Formateur")]
    public class IndexModel : PageModel
    {
        private readonly InscriptionService _inscriptionService;

        public IndexModel(InscriptionService inscriptionService)
        {
            _inscriptionService = inscriptionService;
        }

        public List<Inscription> Participants { get; set; } = new();

        public async Task OnGetAsync()
        {
            var idUtilisateur = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int idFormateur))
            {
                Participants = new List<Inscription>();
                return;
            }

            Participants = await _inscriptionService
                .GetParticipantsByFormateurIdAsync(idFormateur);
        }
    }
}
