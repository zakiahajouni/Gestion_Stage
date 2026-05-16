using GestionStages.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionStages.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<AdminUser> Administrateurs => Set<AdminUser>();
    public DbSet<CandidatUser> Candidats => Set<CandidatUser>();
    public DbSet<EntrepriseUser> EntreprisesUtilisateurs => Set<EntrepriseUser>();
    public DbSet<OffreStage> OffresStages => Set<OffreStage>();
    public DbSet<Candidature> Candidatures => Set<Candidature>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Categorie> Categories => Set<Categorie>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(e =>
        {
            e.HasDiscriminator<string>("Discriminator")
                .HasValue<AdminUser>(GestionStages.Models.Roles.Administrateur)
                .HasValue<CandidatUser>(GestionStages.Models.Roles.Candidat)
                .HasValue<EntrepriseUser>(GestionStages.Models.Roles.Entreprise);
        });

        builder.Entity<OffreStage>(e =>
        {
            e.HasOne(x => x.Entreprise)
                .WithMany(x => x.Offres)
                .HasForeignKey(x => x.EntrepriseUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Candidature>(e =>
        {
            e.HasIndex(x => new { x.CandidatUserId, x.OffreStageId }).IsUnique();
            e.HasOne(x => x.Candidat)
                .WithMany(x => x.Candidatures)
                .HasForeignKey(x => x.CandidatUserId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Offre)
                .WithMany(x => x.Candidatures)
                .HasForeignKey(x => x.OffreStageId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Notification>(e =>
        {
            e.HasOne(x => x.Destinataire)
                .WithMany(x => x.Notifications)
                .HasForeignKey(x => x.DestinataireId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
