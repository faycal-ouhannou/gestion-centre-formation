using System.Collections.Generic;
using GestionCentreFormation.DataAccess.Entities;

namespace GestionCentreFormation.DataAccess.Entities
{
    public class Role
    {
        public int IdRole { get; set; }

        public string NomRole { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Relation avec Utilisateur
        public ICollection<Utilisateur> Utilisateurs { get; set; }  = new List<Utilisateur>();
    }
}
