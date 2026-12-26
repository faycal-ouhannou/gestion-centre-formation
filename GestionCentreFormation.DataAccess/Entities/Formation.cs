using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionCentreFormation.DataAccess.Entities
{
    public class Formation
    {
        public int IdFormation { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Intitule { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Duree { get; set; }

        public decimal Tarif { get; set; }

        // Relation avec SessionFormation
        public ICollection<SessionFormation> Sessions { get; set; }
            = new List<SessionFormation>();
    }
}
