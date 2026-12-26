
using GestionCentreFormation.Business.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace GestionCentreFormation.Pages.Compte
{
    public class ConnexionModel : PageModel
    {
        private readonly AuthentificationService _authentificationService;

        public ConnexionModel(AuthentificationService authentificationService)
        {
            _authentificationService = authentificationService;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string MotDePasse { get; set; } = string.Empty;

        public string? MessageErreur { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            var utilisateur = await _authentificationService.SeConnecterAsync(
                Email,
                MotDePasse
            );

            if (utilisateur == null)
            {
                MessageErreur = "Adresse e-mail ou mot de passe incorrect.";
                return Page();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    utilisateur.IdUtilisateur.ToString()),

                new Claim(ClaimTypes.Name,
                    utilisateur.Prenom + " " + utilisateur.Nom),

                new Claim(ClaimTypes.Email, utilisateur.Email),

                new Claim(ClaimTypes.Role, utilisateur.Role.NomRole)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );


            return utilisateur.Role.NomRole switch
            {
                "Responsable" => RedirectToPage("/Responsable/Index"),
                "Candidat" => RedirectToPage("/Candidat/Index"),
                "Formateur" => RedirectToPage("/Formateur/Index"),
                _ => RedirectToPage("/Compte/Connexion")
            };

        }
    }
}
