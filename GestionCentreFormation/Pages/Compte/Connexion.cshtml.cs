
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
            // ==========================================
            // DIAGNOSTIC TEMPORAIRE
            // ==========================================
            Console.WriteLine("========== TEST CONNEXION ==========");
            Console.WriteLine($"Email reçu : {Email}");
            Console.WriteLine($"Mot de passe vide : {string.IsNullOrEmpty(MotDePasse)}");
            Console.WriteLine($"Longueur du mot de passe : {MotDePasse?.Length ?? 0}");

            bool test = await _authentificationService.TesterMotDePasseAsync(
                Email,
                MotDePasse
            );

            Console.WriteLine($"Résultat vérification hash : {test}");
            Console.WriteLine("===================================");

            // ==========================================
            // CONNEXION NORMALE
            // ==========================================
            var utilisateur = await _authentificationService.SeConnecterAsync(
                Email,
                MotDePasse
            );

            if (utilisateur == null)
            {
                MessageErreur = "Adresse e-mail ou mot de passe incorrect.";
                return Page();
            }

            // ==========================================
            // CREATION DES CLAIMS
            // ==========================================
            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    utilisateur.IdUtilisateur.ToString()
                ),

                new Claim(
                    ClaimTypes.Name,
                    utilisateur.Prenom + " " + utilisateur.Nom
                ),

                new Claim(
                    ClaimTypes.Email,
                    utilisateur.Email
                ),

                new Claim(
                    ClaimTypes.Role,
                    utilisateur.Role.NomRole
                )
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            // ==========================================
            // CONNEXION PAR COOKIE
            // ==========================================
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            // ==========================================
            // REDIRECTION SELON LE ROLE
            // ==========================================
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
