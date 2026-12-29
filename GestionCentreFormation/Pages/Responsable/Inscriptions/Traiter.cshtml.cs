using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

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

        public List<SessionFormation> SessionsDisponibles { get; set; } = new();

        public SelectList? SessionsSelectList { get; set; }

        [BindProperty]
        public int? IdSessionSelectionnee { get; set; }

        [BindProperty]
        public string MotifRefus { get; set; } = string.Empty;

        public string? MessageErreur { get; set; }

        // Charger les informations de la demande et ses sessions
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Console.WriteLine("========== TEST TRAITER ==========");
            Console.WriteLine($"ID reçu : {id}");

            Inscription = await _inscriptionService
                .GetInscriptionByIdAsync(id);

            if (Inscription == null)
            {
                Console.WriteLine("DEMANDE INTROUVABLE");
                return Content($"La page fonctionne, mais la demande {id} est introuvable.");
            }

            Console.WriteLine($"Demande trouvée : {Inscription.ReferenceDossier}");
            Console.WriteLine($"Formation : {Inscription.IdFormation}");
            Console.WriteLine("==================================");

            SessionsDisponibles = await _inscriptionService
                .GetSessionsByFormationIdAsync(Inscription.IdFormation);

            SessionsSelectList = new SelectList(
                SessionsDisponibles,
                nameof(SessionFormation.IdSession),
                nameof(SessionFormation.DateDebut),
                IdSessionSelectionnee);

            return Page();
        }

        // US12 - Affecter une session puis accepter la demande
        public async Task<IActionResult> OnPostAccepterAsync(int id)
        {
            if (!IdSessionSelectionnee.HasValue ||
                IdSessionSelectionnee.Value <= 0)
            {
                MessageErreur = "Veuillez sélectionner une session.";
                await ChargerDemandeAsync(id);
                return Page();
            }

            var inscription = await _inscriptionService
                .GetInscriptionByIdAsync(id);

            if (inscription == null)
                return NotFound();

            // Vérifier que la session appartient à la formation demandée
            var sessions = await _inscriptionService
                .GetSessionsByFormationIdAsync(inscription.IdFormation);

            bool sessionValide = sessions.Any(s =>
                s.IdSession == IdSessionSelectionnee.Value);

            if (!sessionValide)
            {
                MessageErreur =
                    "La session sélectionnée ne correspond pas à la formation demandée.";

                await ChargerDemandeAsync(id);
                return Page();
            }

            // Affecter la session
            inscription.IdSession = IdSessionSelectionnee.Value;

            // Le service recharge la demande en base.
            // Il faut donc enregistrer l'affectation avant de valider.
            var affectation = await _inscriptionService
                .AffecterSessionAsync(id, IdSessionSelectionnee.Value);

            if (!affectation.Succes)
            {
                MessageErreur = affectation.Message;
                await ChargerDemandeAsync(id);
                return Page();
            }

            var resultat = await _inscriptionService
                .ValiderInscriptionAsync(id);

            if (!resultat.Succes)
            {
                MessageErreur = resultat.Message;
                await ChargerDemandeAsync(id);
                return Page();
            }

            TempData["MessageSucces"] = resultat.Message;

            return RedirectToPage("/Responsable/Inscriptions/Index");
        }

        // US15 - Refuser une demande
        public async Task<IActionResult> OnPostRefuserAsync(int id)
        {
            var resultat = await _inscriptionService
                .RefuserInscriptionAsync(id, MotifRefus);

            if (!resultat.Succes)
            {
                MessageErreur = resultat.Message;
                await ChargerDemandeAsync(id);
                return Page();
            }

            TempData["MessageSucces"] = resultat.Message;

            return RedirectToPage("/Responsable/Inscriptions/Index");
        }

        // Recharger les données de la page
        private async Task<IActionResult?> ChargerDemandeAsync(int id)
        {
            Inscription = await _inscriptionService
                .GetInscriptionByIdAsync(id);

            if (Inscription == null)
                return NotFound();

            SessionsDisponibles = await _inscriptionService
                .GetSessionsByFormationIdAsync(Inscription.IdFormation);

            SessionsSelectList = new SelectList(
                SessionsDisponibles,
                nameof(SessionFormation.IdSession),
                nameof(SessionFormation.DateDebut),
                IdSessionSelectionnee);

            return null;
        }
    }
}
