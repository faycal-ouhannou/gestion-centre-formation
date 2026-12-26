
using System;

namespace GestionCentreFormation.Business
{
    public class TestHash
    {
        public static void Main(string[] args)
        {
            string motDePasse = "Admin@12345";

            string hash =
                Services.AuthentificationService.HasherMotDePasse(motDePasse);

            Console.WriteLine("Mot de passe hashé :");
            Console.WriteLine(hash);
        }
    }
}
