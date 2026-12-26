using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionCentreFormation.DataAccess.Entities
{
    public class SessionFormation
    {
        public int IdSession { get; set; }

        public int IdFormation { get; set; }

        public int IdFormateur { get; set; }

        public DateTime DateDebut { get; set; }

        public DateTime DateFin { get; set; }

        public int CapaciteMax { get; set; }

        // Relation avec Formation
        public Formation Formation { get; set; } = null!;

        // Relation avec Utilisateur (Formateur)
        public Utilisateur Formateur { get; set; } = null!;

        // Relation avec Inscription
        public ICollection<Inscription> Inscriptions { get; set; }
            = new List<Inscription>();
    }
}

