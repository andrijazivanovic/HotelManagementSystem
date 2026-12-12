using Hotel.Domen;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hotel.Infrastructure;

public class HotelContext : IdentityDbContext<Zaposleni>
{
    public DbSet<TipSobe> TipoviSoba { get; set; }
    public DbSet<Soba> Sobe { get; set; }
    public DbSet<Gost> Gosti { get; set; }
    public DbSet<Rezervacija> Rezervacije { get; set; }
    public DbSet<RezervacijaSoba> RezervacijeSoba { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb; Initial Catalog=HotelDb; Integrated Security=True;")
            .LogTo(Console.WriteLine, LogLevel.Information) // ispisuje SQL koji EF salje bazi
            .EnableSensitiveDataLogging();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); 

        
        modelBuilder.Entity<TipSobe>()
            .Property(t => t.Naziv)
            .HasMaxLength(100);

        modelBuilder.Entity<TipSobe>()
            .HasIndex(t => t.Naziv)
            .IsUnique();

        
        modelBuilder.Entity<Soba>()
            .HasOne(s => s.TipSobe)
            .WithMany(t => t.Sobe)
            .HasForeignKey(s => s.TipSobeId)
            .OnDelete(DeleteBehavior.Restrict); //tip se ne moze obrisat ako ima soba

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
            .HasConversion<string>() // u bazi pise Slobodna a ne 0
            .HasMaxLength(20);

        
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

        

        modelBuilder.Entity<Rezervacija>()
            .HasOne(r => r.Gost)
            .WithMany(g => g.Rezervacije)
            .HasForeignKey(r => r.GostId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Rezervacija>()
            .Property(r => r.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        modelBuilder.Entity<Rezervacija>()
            .Ignore(r => r.BrojNoci); 

        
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
