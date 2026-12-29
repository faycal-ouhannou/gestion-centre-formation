
using GestionCentreFormation.DataAccess.Entities;
using GestionCentreFormation.DataAccess.Repositories;
using System.Security.Cryptography;

namespace GestionCentreFormation.Business.Services
{
    public class AuthentificationService
    {
        private readonly UtilisateurRepository _utilisateurRepository;

        public AuthentificationService(
            UtilisateurRepository utilisateurRepository)
        {
            _utilisateurRepository = utilisateurRepository;
        }

        // Vérifier les identifiants de connexion
        public async Task<Utilisateur?> SeConnecterAsync(
            string email,
            string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(motDePasse))
            {
                return null;
            }

            var utilisateur =
                await _utilisateurRepository.GetByEmailAsync(email.Trim());

            if (utilisateur == null || !utilisateur.EstActif)
            {
                return null;
            }

            bool motDePasseValide =
                VerifierMotDePasse(motDePasse, utilisateur.MotDePasseHash);

            if (!motDePasseValide)
            {
                return null;
            }

            return utilisateur;
        }

        // Générer un hash sécurisé pour un nouveau mot de passe
        public static string HasherMotDePasse(string motDePasse)
        {
            byte[] sel = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                motDePasse,
                sel,
                210000,
                HashAlgorithmName.SHA256,
                32
            );

            return $"PBKDF2${210000}${Convert.ToBase64String(sel)}${Convert.ToBase64String(hash)}";
        }

        // Vérifier le mot de passe saisi
        private static bool VerifierMotDePasse(
            string motDePasse,
            string hashEnregistre)
        {
            try
            {
                string[] parties = hashEnregistre.Split('$');

                if (parties.Length != 4 || parties[0] != "PBKDF2")
                    return false;

                int iterations = int.Parse(parties[1]);

                if (iterations != 210000)
                    return false;

                byte[] sel = Convert.FromBase64String(parties[2]);
                byte[] hashAttendu = Convert.FromBase64String(parties[3]);

                byte[] hashCalcule = Rfc2898DeriveBytes.Pbkdf2(
                    motDePasse,
                    sel,
                    iterations,
                    HashAlgorithmName.SHA256,
                    hashAttendu.Length
                );

                return CryptographicOperations.FixedTimeEquals(
                    hashCalcule,
                    hashAttendu
                );
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> TesterMotDePasseAsync(
    string email,
    string motDePasse)
        {
            var utilisateur =
                await _utilisateurRepository.GetByEmailAsync(email);

            if (utilisateur == null)
                return false;

            return VerifierMotDePasse(
                motDePasse,
                utilisateur.MotDePasseHash);
        }
    }
}
