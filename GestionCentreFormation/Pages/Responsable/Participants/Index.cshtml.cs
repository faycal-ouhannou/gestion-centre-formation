
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionCentreFormation.Pages.Responsable.Participants
{
    [Authorize(Roles = "Responsable")]
    public class IndexModel : PageModel
    {
        private readonly InscriptionService _inscriptionService;

        public IndexModel(InscriptionService inscriptionService)
        {
            _inscriptionService = inscriptionService;
        }

        public List<SessionFormation> Sessions { get; set; } = new();

        public List<Inscription> Participants { get; set; } = new();

        public SelectList? SessionsSelectList { get; set; }

        public int? IdSessionSelectionnee { get; set; }

        public async Task OnGetAsync(int? idSession)
        {
            IdSessionSelectionnee = idSession;

            Sessions = await _inscriptionService.GetSessionsDisponiblesAsync();

            SessionsSelectList = new SelectList(
                Sessions,
                "IdSession",
                "IdSession",
                idSession);

            if (idSession.HasValue && idSession.Value > 0)
            {
                Participants = await _inscriptionService
                    .GetParticipantsBySessionIdAsync(idSession.Value);
            }
        }
    }
}
