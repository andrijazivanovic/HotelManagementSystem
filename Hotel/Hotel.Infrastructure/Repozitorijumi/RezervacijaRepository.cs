using Hotel.Domen;
using Hotel.Application.Repozitorijumi;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repozitorijumi;

public class RezervacijaRepository : IRezervacijaRepository
{
    private readonly HotelContext context;

    public RezervacijaRepository(HotelContext context)
    {
        this.context = context;
    }

    public Task<List<Rezervacija>> PretraziAsync(int? gostId, CancellationToken ct)
    {
        var upit = context.Rezervacije
            .AsNoTracking()
            .Include(r => r.Gost)
            .Include(r => r.Zaposleni)
            .Include(r => r.RezervacijeSoba)
                .ThenInclude(rs => rs.Soba)
            .AsQueryable();

        if (gostId.HasValue)
        {
            upit = upit.Where(r => r.GostId == gostId.Value);
        }

        return upit.OrderBy(r => r.DatumOd).ToListAsync(ct);
    }

    public Task<Rezervacija?> VratiPoIdAsync(int id, CancellationToken ct) =>
        context.Rezervacije
            .Include(r => r.Gost)
            .Include(r => r.Zaposleni)
            .Include(r => r.RezervacijeSoba)
                .ThenInclude(rs => rs.Soba)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    // dva perioda se preklapaju ako postojeci pocinje pre kraja novog i zavrsava se posle pocetka novog
    public Task<bool> SobaZauzetaAsync(int sobaId, DateOnly datumOd, DateOnly datumDo, CancellationToken ct) =>
        context.RezervacijeSoba.AnyAsync(rs =>
            rs.SobaId == sobaId &&
            rs.Rezervacija!.Status != StatusRezervacije.Otkazana &&
            rs.Rezervacija.DatumOd < datumDo &&
            datumOd < rs.Rezervacija.DatumDo, ct);

    public void Dodaj(Rezervacija rezervacija) => context.Rezervacije.Add(rezervacija);
}
