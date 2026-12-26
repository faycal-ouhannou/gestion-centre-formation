using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionCentreFormation.DataAccess.Entities
{
    public class Utilisateur
    {
        public int IdUtilisateur { get; set; }

        public string Nom { get; set; } = string.Empty;

        public string Prenom { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string MotDePasseHash { get; set; } = string.Empty;

        public int IdRole { get; set; }

        public bool EstActif { get; set; } = true;

        public DateTime DateCreation { get; set; }

        public Role Role { get; set; } = null!;
    }
}
