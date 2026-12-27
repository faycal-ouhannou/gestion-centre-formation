
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Formations
{
    [Authorize(Roles = "Responsable")]
    public class ModifierModel : PageModel
    {
        private readonly FormationService _formationService;

        public ModifierModel(FormationService formationService)
        {
            _formationService = formationService;
        }

        [BindProperty]
        public Formation Formation { get; set; } = new();

        public string? MessageErreur { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var formation = await _formationService.GetFormationByIdAsync(id);

            if (formation == null)
                return NotFound();

            Formation = formation;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var resultat =
                await _formationService.ModifierFormationAsync(Formation);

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
