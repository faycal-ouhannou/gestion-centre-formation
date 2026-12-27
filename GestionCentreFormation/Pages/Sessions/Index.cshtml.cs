
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Sessions
{
    [Authorize(Roles = "Responsable")]
    public class IndexModel : PageModel
    {
        private readonly SessionFormationService _sessionService;

        public IndexModel(SessionFormationService sessionService)
        {
            _sessionService = sessionService;
        }

        public List<SessionFormation> Sessions { get; set; } = new();

        public string? MessageSucces { get; set; }

        public async Task OnGetAsync()
        {
            Sessions = await _sessionService.GetAllSessionsAsync();

            MessageSucces = TempData["MessageSucces"] as string;
        }
    }
}
