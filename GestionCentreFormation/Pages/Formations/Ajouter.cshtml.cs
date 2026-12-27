
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Formations
{
    [Authorize(Roles = "Responsable")]
    public class AjouterModel : PageModel
    {
        private readonly FormationService _formationService;

        public AjouterModel(FormationService formationService)
        {
            _formationService = formationService;
        }

        [BindProperty]
        public Formation Formation { get; set; } = new();

        public string? MessageErreur { get; set; }

        public string? MessageSucces { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var resultat = await _formationService.AjouterFormationAsync(Formation);

            if (!resultat.Succes)
            {
                MessageErreur = resultat.Message;
                return Page();
            }

            TempData["MessageSucces"] = resultat.Message;

            return RedirectToPage("/Formations/Index");
        }
    }
}
