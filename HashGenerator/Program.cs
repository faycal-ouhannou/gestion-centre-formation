
using System;
using System.Security.Cryptography;

string motDePasse = "Candidat@123";

// Générer un nouveau sel aléatoire
byte[] sel = RandomNumberGenerator.GetBytes(16);

// Générer le hash avec PBKDF2
int iterations = 210000;

byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
    motDePasse,
    sel,
    iterations,
    HashAlgorithmName.SHA256,
    32
);

// Construire la chaîne à enregistrer dans MySQL
string hashEnregistre =
    $"PBKDF2${iterations}${Convert.ToBase64String(sel)}${Convert.ToBase64String(hash)}";

Console.WriteLine("Mot de passe : " + motDePasse);
Console.WriteLine();
Console.WriteLine("NOUVEAU HASH :");
Console.WriteLine(hashEnregistre);
Console.WriteLine();
Console.WriteLine("Longueur du hash complet : " + hashEnregistre.Length);
Console.WriteLine("Longueur de la partie Base64 : " + Convert.ToBase64String(hash).Length);
 