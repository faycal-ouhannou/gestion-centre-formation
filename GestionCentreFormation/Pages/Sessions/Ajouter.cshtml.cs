
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionCentreFormation.Pages.Sessions
{
    [Authorize(Roles = "Responsable")]
    public class AjouterModel : PageModel
    {
        private readonly SessionFormationService _sessionService;

        public AjouterModel(SessionFormationService sessionService)
        {
            _sessionService = sessionService;
        }

        [BindProperty]
        public SessionFormation Session { get; set; } = new();

        public List<SelectListItem> Formations { get; set; } = new();

        public List<SelectListItem> Formateurs { get; set; } = new();

        public string? MessageErreur { get; set; }

        // Afficher le formulaire
        public async Task<IActionResult> OnGetAsync()
        {
            Session.DateDebut = DateTime.Today;
            Session.DateFin = DateTime.Today.AddDays(1);
            Session.CapaciteMax = 30;

            await ChargerListesAsync();

            return Page();
        }

        // Enregistrer une nouvelle session
        public async Task<IActionResult> OnPostAsync()
        {
            var resultat =
                await _sessionService.AjouterSessionAsync(Session);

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
