

using GestionCentreFormation.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionCentreFormation.DataAccess.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Les six tables
        public DbSet<Role> Roles { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Candidat> Candidats { get; set; }
        public DbSet<Formation> Formations { get; set; }
        public DbSet<SessionFormation> SessionsFormation { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Role
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("Role");
                entity.HasKey(e => e.IdRole);

                entity.Property(e => e.NomRole)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.HasIndex(e => e.NomRole).IsUnique();
            });

            // Utilisateur
            modelBuilder.Entity<Utilisateur>(entity =>
            {
                entity.ToTable("Utilisateur");
                entity.HasKey(e => e.IdUtilisateur);

                entity.Property(e => e.Nom)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.Prenom)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.MotDePasseHash)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.DateCreation)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.EstActif)
                    .HasDefaultValue(true);

                entity.HasIndex(e => e.Email).IsUnique();

                entity.HasOne(e => e.Role)
                    .WithMany(e => e.Utilisateurs)
                    .HasForeignKey(e => e.IdRole);
            });

            // Candidat
            modelBuilder.Entity<Candidat>(entity =>
            {
                entity.ToTable("Candidat");
                entity.HasKey(e => e.IdCandidat);

                entity.Property(e => e.Nom)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.Prenom)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasIndex(e => e.IdUtilisateur).IsUnique();

                entity.HasOne(e => e.Utilisateur)
                    .WithOne()
                    .HasForeignKey<Candidat>(e => e.IdUtilisateur)
                    .IsRequired(false);
            });

            // Formation
            modelBuilder.Entity<Formation>(entity =>
            {
                entity.ToTable("Formation");
                entity.HasKey(e => e.IdFormation);

                entity.Property(e => e.Code)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(e => e.Intitule)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Tarif)
                    .HasPrecision(10, 2);

                entity.HasIndex(e => e.Code).IsUnique();
            });

            // SessionFormation
            modelBuilder.Entity<SessionFormation>(entity =>
            {
                entity.ToTable("SessionFormation");
                entity.HasKey(e => e.IdSession);

                entity.HasOne(e => e.Formation)
                    .WithMany(e => e.Sessions)
                    .HasForeignKey(e => e.IdFormation);

                entity.HasOne(e => e.Formateur)
                    .WithMany()
                    .HasForeignKey(e => e.IdFormateur);
            });

            // Inscription
            modelBuilder.Entity<Inscription>(entity =>
            {
                entity.ToTable("Inscription");
                entity.HasKey(e => e.IdInscription);

                entity.Property(e => e.ReferenceDossier)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(e => e.Statut)
                    .HasMaxLength(20)
                    .IsRequired()
                    .HasDefaultValue("En attente");

                entity.Property(e => e.DateDemande)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.MotifRefus)
                    .HasMaxLength(255);

                entity.HasIndex(e => e.ReferenceDossier)
                    .IsUnique();

                // Relation obligatoire avec Candidat
                entity.HasOne(e => e.Candidat)
                    .WithMany()
                    .HasForeignKey(e => e.IdCandidat)
                    .IsRequired();

                // Relation obligatoire avec Formation
                entity.HasOne(e => e.Formation)
                    .WithMany()
                    .HasForeignKey(e => e.IdFormation)
                    .IsRequired();

                // Relation facultative avec SessionFormation
                entity.HasOne(e => e.SessionFormation)
                    .WithMany(e => e.Inscriptions)
                    .HasForeignKey(e => e.IdSession)
                    .IsRequired(false);
            });
        }
    }
}

