
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionCentreFormation.Pages.Sessions
{
    [Authorize(Roles = "Responsable")]
    public class ModifierModel : PageModel
    {
        private readonly SessionFormationService _sessionService;

        public ModifierModel(SessionFormationService sessionService)
        {
            _sessionService = sessionService;
        }

        [BindProperty]
        public SessionFormation Session { get; set; } = new();

        public List<SelectListItem> Formations { get; set; } = new();

        public List<SelectListItem> Formateurs { get; set; } = new();

        public string? MessageErreur { get; set; }

        // Charger la session à modifier
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var session = await _sessionService.GetSessionByIdAsync(id);

            if (session == null)
                return NotFound();

            Session = session;

            await ChargerListesAsync();

            return Page();
        }

        // Enregistrer les modifications
        public async Task<IActionResult> OnPostAsync()
        {
            var resultat =
                await _sessionService.ModifierSessionAsync(Session);

            if (!resultat.Succes)
            {
                MessageErreur = resultat.Message;
                await ChargerListesAsync();
                return Page();
            }

            TempData["MessageSucces"] = resultat.Message;

            return RedirectToPage("/Sessions/Index");
        }

        // Charger les formations et les formateurs
        private async Task ChargerListesAsync()
        {
            var formations = await _sessionService.GetFormationsAsync();

            Formations = formations.Select(f => new SelectListItem
            {
                Value = f.IdFormation.ToString(),
                Text = f.Intitule
            }).ToList();

            var formateurs = await _sessionService.GetFormateursAsync();

            Formateurs = formateurs.Select(f => new SelectListItem
            {
                Value = f.IdUtilisateur.ToString(),
                Text = f.Nom + " " + f.Prenom
            }).ToList();
        }
    }
}
