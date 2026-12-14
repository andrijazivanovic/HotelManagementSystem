using Hotel.Domen;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure;

// Pri pokretanju aplikacije: primeni migracije, napravi uloge, zaposlene i pocetne podatke.
public static class PocetniPodaci
{
    public static async Task PopuniAsync(HotelContext context, UserManager<Zaposleni> userManager, RoleManager<IdentityRole> roleManager)
    {
        await context.Database.MigrateAsync();

        foreach (var uloga in new[] { Uloge.Menadzer, Uloge.Recepcioner })
        {
            if (!await roleManager.RoleExistsAsync(uloga))
            {
                await roleManager.CreateAsync(new IdentityRole(uloga));
            }
        }

        await DodajZaposlenogAsync(userManager, "menadzer", "menadzer123", "Milan", "Milic", Uloge.Menadzer);
        await DodajZaposlenogAsync(userManager, "recepcioner", "recepcioner123", "Jelena", "Jovic", Uloge.Recepcioner);

        if (await context.TipoviSoba.AnyAsync())
        {
            return; // podaci vec postoje
        }

        var jednokrevetna = new TipSobe { Naziv = "Jednokrevetna", Kapacitet = 1 };
        var dvokrevetna = new TipSobe { Naziv = "Dvokrevetna", Kapacitet = 2 };
        var apartman = new TipSobe { Naziv = "Apartman", Kapacitet = 4 };
        context.TipoviSoba.AddRange(jednokrevetna, dvokrevetna, apartman);

        // 10 soba: 101-105 i 201-205
        for (int sprat = 1; sprat <= 2; sprat++)
        {
            for (int i = 1; i <= 5; i++)
            {
                var tip = i <= 2 ? jednokrevetna : i <= 4 ? dvokrevetna : apartman;
                context.Sobe.Add(new Soba
                {
                    BrojSobe = $"{sprat}0{i}",
                    Sprat = sprat,
                    TipSobe = tip,
                    CenaPoNoci = tip == jednokrevetna ? 4000m : tip == dvokrevetna ? 6500m : 12000m,
                    Status = StatusSobe.Slobodna
                });
            }
        }

        context.Gosti.AddRange(
            new Gost { Ime = "Marko", Prezime = "Markovic", Email = "marko@mail.com", Telefon = "067111222" },
            new Gost { Ime = "Ana", Prezime = "Anic", Email = "ana@mail.com" },
            new Gost { Ime = "Petar", Prezime = "Petrovic", Email = "petar@mail.com", Telefon = "069333444" });

        await context.SaveChangesAsync();
    }

    private static async Task DodajZaposlenogAsync(UserManager<Zaposleni> userManager,
        string korisnickoIme, string lozinka, string ime, string prezime, string uloga)
    {
        if (await userManager.FindByNameAsync(korisnickoIme) != null)
        {
            return;
        }

        var zaposleni = new Zaposleni
        {
            UserName = korisnickoIme,
            Email = $"{korisnickoIme}@hotel.com",
            Ime = ime,
            Prezime = prezime
        };

        var rezultat = await userManager.CreateAsync(zaposleni, lozinka);
        if (rezultat.Succeeded)
        {
            await userManager.AddToRoleAsync(zaposleni, uloga);
        }
    }
}
