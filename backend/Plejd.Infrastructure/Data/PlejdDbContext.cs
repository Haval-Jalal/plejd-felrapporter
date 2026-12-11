using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Plejd.Domain;
using Plejd.Infrastructure.Identity;

namespace Plejd.Infrastructure.Data;

public class PlejdDbContext : IdentityDbContext<ApplicationUser>
{
    public PlejdDbContext(DbContextOptions<PlejdDbContext> options) : base(options) { }

    public DbSet<Foretag> Foretag => Set<Foretag>();
    public DbSet<Produkt> Produkter => Set<Produkt>();
    public DbSet<Installation> Installationer => Set<Installation>();
    public DbSet<InstallationProdukt> InstallationProdukter => Set<InstallationProdukt>();
    public DbSet<Felrapport> Felrapporter => Set<Felrapport>();
    public DbSet<RapportProdukt> RapportProdukter => Set<RapportProdukt>();
    public DbSet<RapportMeddelande> RapportMeddelanden => Set<RapportMeddelande>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Foretag>().Property(f => f.Namn).HasMaxLength(200).IsRequired();

        b.Entity<Produkt>(e =>
        {
            e.Property(p => p.Modell).HasMaxLength(100).IsRequired();
            e.Property(p => p.Artikelnummer).HasMaxLength(50).IsRequired();
        });

        b.Entity<Installation>(e =>
        {
            e.Property(i => i.Alias).HasMaxLength(200).IsRequired();
            e.Property(i => i.Referensnummer).HasMaxLength(50).IsRequired();
            e.HasIndex(i => i.Referensnummer).IsUnique();
            e.Property(i => i.Byggnadstyp).HasMaxLength(50).IsRequired();
            e.HasOne(i => i.Foretag).WithMany(f => f.Installationer)
                .HasForeignKey(i => i.ForetagId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<InstallationProdukt>(e =>
        {
            e.Property(ip => ip.Firmware).HasMaxLength(50).IsRequired();
            e.HasOne(ip => ip.Installation).WithMany(i => i.Produkter)
                .HasForeignKey(ip => ip.InstallationId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(ip => ip.Produkt).WithMany()
                .HasForeignKey(ip => ip.ProduktId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Felrapport>(e =>
        {
            e.Property(f => f.Beskrivning).HasMaxLength(2000).IsRequired();
            e.Property(f => f.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            e.Property(f => f.Utfall).HasConversion<string>().HasMaxLength(30);
            e.Property(f => f.SkapadAvAnvandareId).IsRequired();
            e.HasOne(f => f.Installation).WithMany(i => i.Felrapporter)
                .HasForeignKey(f => f.InstallationId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<RapportProdukt>(e =>
        {
            e.HasIndex(rp => new { rp.FelrapportId, rp.InstallationProduktId }).IsUnique();
            e.HasOne(rp => rp.Felrapport).WithMany(f => f.Produkter)
                .HasForeignKey(rp => rp.FelrapportId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(rp => rp.InstallationProdukt).WithMany()
                .HasForeignKey(rp => rp.InstallationProduktId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<RapportMeddelande>(e =>
        {
            e.Property(m => m.Text).HasMaxLength(2000).IsRequired();
            e.Property(m => m.ForfattareId).IsRequired();
            e.HasOne(m => m.Felrapport).WithMany(f => f.Meddelanden)
                .HasForeignKey(m => m.FelrapportId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
