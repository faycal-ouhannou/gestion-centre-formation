
using System.Security.Claims;
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Formateur.Sessions
{
    [Authorize(Roles = "Formateur")]
    public class IndexModel : PageModel
    {
        private readonly SessionFormationService _sessionService;

        public IndexModel(SessionFormationService sessionService)
        {
            _sessionService = sessionService;
        }

        public List<SessionFormation> Sessions { get; set; } = new();

        public async Task OnGetAsync()
        {
            var idUtilisateur = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int idFormateur))
            {
                Sessions = new List<SessionFormation>();
                return;
            }

            Sessions = await _sessionService
                .GetSessionsByFormateurIdAsync(idFormateur);
        }
    }
}
