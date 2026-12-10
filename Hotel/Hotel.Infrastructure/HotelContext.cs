using Hotel.Domen;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel.Infrastructure
{
    public class HotelContext : IdentityDbContext<Zaposleni>
    {
        public DbSet<TipSobe> TipoviSoba { get; set; }
        public DbSet<Soba> Sobe { get; set; }
        public DbSet<Gost> Gosti { get; set; }
        public DbSet<Rezervacija> Rezervacije { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb; Initial Catalog=HotelDb; Integrated Security=True;")
                .LogTo(Console.WriteLine)
                .EnableSensitiveDataLogging();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            modelBuilder.Entity<Soba>()
                .HasOne(s => s.TipSobe)
                .WithMany(t => t.Sobe)
                .HasForeignKey(s => s.TipSobeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Soba>()
                .Property(s => s.CenaPoNoci)
                .HasPrecision(10, 2);

            
            modelBuilder.Entity<Rezervacija>()
                .HasOne(r => r.Gost)
                .WithMany(g => g.Rezervacije)
                .HasForeignKey(r => r.GostId);

            
            modelBuilder.Entity<RezervacijaSoba>()
                .HasKey(rs => new { rs.RezervacijaId, rs.SobaId });

            modelBuilder.Entity<RezervacijaSoba>()
                .HasOne(rs => rs.Rezervacija)
                .WithMany(r => r.RezervacijeSoba)
                .HasForeignKey(rs => rs.RezervacijaId);

            modelBuilder.Entity<RezervacijaSoba>()
                .HasOne(rs => rs.Soba)
                .WithMany(s => s.RezervacijeSoba)
                .HasForeignKey(rs => rs.SobaId);

            modelBuilder.Entity<RezervacijaSoba>()
                .Property(rs => rs.CenaPoNoci)
                .HasPrecision(10, 2);
        }
    }
}