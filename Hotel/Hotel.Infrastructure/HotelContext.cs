using Hotel.Domen;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure;

public class HotelContext : IdentityDbContext<Zaposleni>
{
    public DbSet<TipSobe> TipoviSoba { get; set; }
    public DbSet<Soba> Sobe { get; set; }
    public DbSet<Gost> Gosti { get; set; }
    public DbSet<Rezervacija> Rezervacije { get; set; }
    public DbSet<RezervacijaSoba> RezervacijeSoba { get; set; }

    // connection string i logovanje se podesavaju u Program.cs (AddDbContext),
    // a connection string se cita iz appsettings.json
    public HotelContext(DbContextOptions<HotelContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); 

        // TipSobe 
        modelBuilder.Entity<TipSobe>()
            .Property(t => t.Naziv)
            .HasMaxLength(100);

        modelBuilder.Entity<TipSobe>()
            .HasIndex(t => t.Naziv)
            .IsUnique();

        //  Soba + 1:N TipSobe -> Soba
        modelBuilder.Entity<Soba>()
            .HasOne(s => s.TipSobe)
            .WithMany(t => t.Sobe)
            .HasForeignKey(s => s.TipSobeId)
            .OnDelete(DeleteBehavior.Restrict); 

        modelBuilder.Entity<Soba>()
            .Property(s => s.BrojSobe)
            .HasMaxLength(10);

        modelBuilder.Entity<Soba>()
            .HasIndex(s => s.BrojSobe)
            .IsUnique();

        modelBuilder.Entity<Soba>()
            .Property(s => s.CenaPoNoci)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Soba>()
            .Property(s => s.Status)
            .HasConversion<string>() 
            .HasMaxLength(20);

        // EF je dodaje u WHERE svakog UPDATE-a: ... WHERE Id = @id AND RowVersion = @staraVerzija
        modelBuilder.Entity<Soba>()
            .Property(s => s.RowVersion)
            .IsRowVersion();

        //  Gost
        modelBuilder.Entity<Gost>()
            .Property(g => g.Ime)
            .HasMaxLength(50);

        modelBuilder.Entity<Gost>()
            .Property(g => g.Prezime)
            .HasMaxLength(50);

        modelBuilder.Entity<Gost>()
            .Property(g => g.Email)
            .HasMaxLength(100);

        modelBuilder.Entity<Gost>()
            .HasIndex(g => g.Email)
            .IsUnique();

        modelBuilder.Entity<Gost>()
            .Property(g => g.Telefon)
            .HasMaxLength(30);

        // Rezervacija + 1:N Gost -> Rezervacija
        modelBuilder.Entity<Rezervacija>()
            .HasOne(r => r.Gost)
            .WithMany(g => g.Rezervacije)
            .HasForeignKey(r => r.GostId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Rezervacija>()
            .HasOne(r => r.Zaposleni)
            .WithMany()
            .HasForeignKey(r => r.ZaposleniId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Rezervacija>()
            .Property(r => r.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        modelBuilder.Entity<Rezervacija>()
            .Ignore(r => r.BrojNoci); 

        //  M:N Rezervacija <-> Soba sa dodatnim podatkom 
        modelBuilder.Entity<RezervacijaSoba>()
            .HasKey(rs => new { rs.RezervacijaId, rs.SobaId });

        modelBuilder.Entity<RezervacijaSoba>()
            .HasOne(rs => rs.Rezervacija)
            .WithMany(r => r.RezervacijeSoba)
            .HasForeignKey(rs => rs.RezervacijaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RezervacijaSoba>()
            .HasOne(rs => rs.Soba)
            .WithMany(s => s.RezervacijeSoba)
            .HasForeignKey(rs => rs.SobaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RezervacijaSoba>()
            .Property(rs => rs.CenaPoNoci)
            .HasPrecision(10, 2);
    }
}
