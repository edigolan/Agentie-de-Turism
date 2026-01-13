using Microsoft.EntityFrameworkCore;
using AgentieTurism.Models;

namespace AgentieTurism.Data;

public class AgentieTurismContext : DbContext
{
    public AgentieTurismContext(DbContextOptions<AgentieTurismContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSnakeCaseNamingConvention();
    }

    public DbSet<Client> Clienti { get; set; }
    public DbSet<Destinatie> Destinatii { get; set; }
    public DbSet<Hotel> Hoteluri { get; set; }
    public DbSet<Transport> Transporturi { get; set; }
    public DbSet<Angajat> Angajati { get; set; }
    public DbSet<Pachet> Pachete { get; set; }
    public DbSet<Rezervare> Rezervari { get; set; }
    public DbSet<Plata> Plati { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Client
        modelBuilder.Entity<Client>()
            .HasIndex(c => c.Email)
            .IsUnique();

        modelBuilder.Entity<Client>()
            .HasIndex(c => c.Cnp)
            .IsUnique();

        // Hotel -> Destinatie
        modelBuilder.Entity<Hotel>()
            .HasOne(h => h.Destinatie)
            .WithMany(d => d.Hoteluri)
            .HasForeignKey(h => h.IdDestinatie)
            .OnDelete(DeleteBehavior.Restrict);

        // Pachet -> Destinatie
        modelBuilder.Entity<Pachet>()
            .HasOne(p => p.Destinatie)
            .WithMany(d => d.Pachete)
            .HasForeignKey(p => p.IdDestinatie)
            .OnDelete(DeleteBehavior.Restrict);

        // Pachet -> Hotel
        modelBuilder.Entity<Pachet>()
            .HasOne(p => p.Hotel)
            .WithMany(h => h.Pachete)
            .HasForeignKey(p => p.IdHotel)
            .OnDelete(DeleteBehavior.Restrict);

        // Pachet -> Transport
        modelBuilder.Entity<Pachet>()
            .HasOne(p => p.Transport)
            .WithMany(t => t.Pachete)
            .HasForeignKey(p => p.IdTransport)
            .OnDelete(DeleteBehavior.Restrict);

        // Rezervare -> Client
        modelBuilder.Entity<Rezervare>()
            .HasOne(r => r.Client)
            .WithMany(c => c.Rezervari)
            .HasForeignKey(r => r.IdClient)
            .OnDelete(DeleteBehavior.Cascade);

        // Rezervare -> Pachet
        modelBuilder.Entity<Rezervare>()
            .HasOne(r => r.Pachet)
            .WithMany(p => p.Rezervari)
            .HasForeignKey(r => r.IdPachet)
            .OnDelete(DeleteBehavior.Restrict);

        // Rezervare -> Angajat
        modelBuilder.Entity<Rezervare>()
            .HasOne(r => r.Angajat)
            .WithMany(a => a.Rezervari)
            .HasForeignKey(r => r.IdAngajat)
            .OnDelete(DeleteBehavior.Restrict);

        // Plata -> Rezervare
        modelBuilder.Entity<Plata>()
            .HasOne(p => p.Rezervare)
            .WithMany(r => r.Plati)
            .HasForeignKey(p => p.IdRezervare)
            .OnDelete(DeleteBehavior.Cascade);

        // Index compus pentru optimizare (Cerinta 6)
        modelBuilder.Entity<Rezervare>()
            .HasIndex(r => new { r.IdClient, r.Status })
            .HasDatabaseName("idx_rezervari_client_status");
    }
}
