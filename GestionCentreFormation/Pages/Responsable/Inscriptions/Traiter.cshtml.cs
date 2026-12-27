
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Responsable.Inscriptions
{
    [Authorize(Roles = "Responsable")]
    public class TraiterModel : PageModel
    {
        private readonly InscriptionService _inscriptionService;

        public TraiterModel(InscriptionService inscriptionService)
        {
            _inscriptionService = inscriptionService;
        }

        public Inscription? Inscription { get; set; }

        [BindProperty]
        public string MotifRefus { get; set; } = string.Empty;

        public string? MessageErreur { get; set; }

        // Afficher les informations de la demande
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Inscription = await _inscriptionService
                .GetInscriptionByIdAsync(id);

            if (Inscription == null)
            {
                return NotFound();
            }

            return Page();
        }

        // US07 et US08 - Accepter une demande
        public async Task<IActionResult> OnPostAccepterAsync(int id)
        {
            var resultat = await _inscriptionService
                .ValiderInscriptionAsync(id);

            if (!resultat.Succes)
            {
                MessageErreur = resultat.Message;

                Inscription = await _inscriptionService
                    .GetInscriptionByIdAsync(id);

                if (Inscription == null)
                    return NotFound();

                return Page();
            }

            TempData["MessageSucces"] = resultat.Message;

            return RedirectToPage(
                "/Responsable/Inscriptions/Index");
        }

        // US07 - Refuser une demande
        public async Task<IActionResult> OnPostRefuserAsync(int id)
        {
            var resultat = await _inscriptionService
                .RefuserInscriptionAsync(id, MotifRefus);

            if (!resultat.Succes)
            {
                MessageErreur = resultat.Message;

                Inscription = await _inscriptionService
                    .GetInscriptionByIdAsync(id);

                if (Inscription == null)
                    return NotFound();

                return Page();
            }

            TempData["MessageSucces"] = resultat.Message;

            return RedirectToPage(
                "/Responsable/Inscriptions/Index");
        }
    }
}
