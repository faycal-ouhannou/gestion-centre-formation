
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Net.Mail;

namespace GestionCentreFormation.Pages.Candidat.Inscriptions
{
    [Authorize(Roles = "Candidat")]
    public class DemanderModel : PageModel
    {
        private readonly InscriptionService _inscriptionService;

        public DemanderModel(InscriptionService inscriptionService)
        {
            _inscriptionService = inscriptionService;
        }

        public Formation? Formation { get; set; }

        public GestionCentreFormation.DataAccess.Entities.Candidat? ProfilCandidat
        {
            get;
            set;
        }

        public string? MessageErreur { get; set; }

        [BindProperty]
        public int IdFormation { get; set; }

        [BindProperty]
        public string Nom { get; set; } = string.Empty;

        [BindProperty]
        public string Prenom { get; set; } = string.Empty;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(int idFormation)
        {
            IdFormation = idFormation;

            bool resultat = await ChargerInformationsAsync();

            if (!resultat)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            bool resultat = await ChargerInformationsAsync();

            if (!resultat)
                return NotFound();

            if (ProfilCandidat == null)
            {
                MessageErreur = "Aucun profil candidat n'est associé à votre compte.";
                return Page();
            }

            if (string.IsNullOrWhiteSpace(Nom) ||
                string.IsNullOrWhiteSpace(Prenom) ||
                string.IsNullOrWhiteSpace(Email))
            {
                MessageErreur = "Veuillez remplir tous les champs.";
                return Page();
            }

            if (!MailAddress.TryCreate(Email, out _))
            {
                MessageErreur = "Veuillez saisir une adresse électronique valide.";
                return Page();
            }

            var idUtilisateurText = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(idUtilisateurText, out int idUtilisateur))
            {
                MessageErreur = "Impossible d'identifier votre compte.";
                return Page();
            }

            var demande = await _inscriptionService.SoumettreInscriptionAsync(
                idUtilisateur,
                IdFormation,
                Nom.Trim(),
                Prenom.Trim(),
                Email.Trim()
            );

            if (!demande.Succes)
            {
                MessageErreur = demande.Message;
                return Page();
            }

            TempData["MessageSucces"] = demande.Message;

            return RedirectToPage("/Candidat/Inscriptions/Index");
        }

        private async Task<bool> ChargerInformationsAsync()
        {
            if (IdFormation <= 0)
                return false;

            Formation = await _inscriptionService.GetFormationByIdAsync(
                IdFormation
            );

            if (Formation == null)
                return false;

            var idUtilisateurText = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(idUtilisateurText, out int idUtilisateur))
            {
                MessageErreur = "Impossible d'identifier votre compte.";
                return false;
            }

            ProfilCandidat = await _inscriptionService.GetCandidatByUtilisateurIdAsync(
                idUtilisateur
            );

            if (ProfilCandidat != null && !Request.Method.Equals("POST", StringComparison.OrdinalIgnoreCase))
            {
                Nom = ProfilCandidat.Nom;
                Prenom = ProfilCandidat.Prenom;
                Email = ProfilCandidat.Email;
            }

            return true;
        }
    }
}
