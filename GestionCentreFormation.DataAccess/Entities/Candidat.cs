using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionCentreFormation.DataAccess.Entities
{
    public class Candidat
    {
        public int IdCandidat { get; set; }

        public string Nom { get; set; } = string.Empty;

        public string Prenom { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Lien facultatif avec un compte utilisateur
        public int? IdUtilisateur { get; set; }

        // Relation avec Utilisateur
        public Utilisateur? Utilisateur { get; set; }
    }
}
