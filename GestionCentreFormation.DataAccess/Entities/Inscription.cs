
namespace GestionCentreFormation.DataAccess.Entities
{
    public class Inscription
    {
        public int IdInscription { get; set; }

        public int IdCandidat { get; set; }

        public int IdFormation { get; set; }

        public int? IdSession { get; set; }

        public string ReferenceDossier { get; set; } = string.Empty;

        public DateTime DateDemande { get; set; }

        public string Statut { get; set; } = "En attente";

        public string? MotifRefus { get; set; }

        // Relation avec Candidat
        public Candidat Candidat { get; set; } = null!;

        // Relation avec Formation
        public Formation Formation { get; set; } = null!;

        // Relation facultative avec SessionFormation
        public SessionFormation? SessionFormation { get; set; }
    }
}
