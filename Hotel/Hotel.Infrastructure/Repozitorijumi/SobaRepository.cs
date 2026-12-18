using Hotel.Domen;
using Hotel.Application.Repozitorijumi;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repozitorijumi;

public class SobaRepository : ISobaRepository
{
    private readonly HotelContext context;

    public SobaRepository(HotelContext context)
    {
        this.context = context;
    }

    public Task<List<Soba>> PretraziAsync(int? tipSobeId, StatusSobe? status, CancellationToken ct)
    {
        var upit = context.Sobe.AsNoTracking().Include(s => s.TipSobe).AsQueryable();

        if (tipSobeId.HasValue)
        {
            upit = upit.Where(s => s.TipSobeId == tipSobeId.Value);
        }
        if (status.HasValue)
        {
            upit = upit.Where(s => s.Status == status.Value);
        }

        return upit.OrderBy(s => s.BrojSobe).ToListAsync(ct);
    }

    // bez AsNoTracking: soba se prati da bi SaveChanges znao sta je izmenjeno
    public Task<Soba?> VratiPoIdAsync(int id, CancellationToken ct) =>
        context.Sobe.Include(s => s.TipSobe).FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<List<Soba>> VratiPoIdjevimaAsync(IEnumerable<int> idjevi, CancellationToken ct)
    {
        var lista = idjevi.ToList();
        return context.Sobe.Where(s => lista.Contains(s.Id)).ToListAsync(ct);
    }

    public Task<bool> PostojiBrojAsync(string brojSobe, int? osimId, CancellationToken ct) =>
        context.Sobe.AnyAsync(s => s.BrojSobe == brojSobe && (osimId == null || s.Id != osimId), ct);

    public Task<bool> ImaRezervacijeAsync(int id, CancellationToken ct) =>
        context.RezervacijeSoba.AnyAsync(rs => rs.SobaId == id, ct);

    public void Dodaj(Soba soba) => context.Sobe.Add(soba);

    public void Obrisi(Soba soba) => context.Sobe.Remove(soba);

    // Tema 8: KLJUCNI KORAK.
    // EF u WHERE stavlja ORIGINALNU vrednost RowVersion-a. Bez ovoga bi to bila verzija
    // koju je handler upravo ucitao (uvek najnovija), pa zastita ne bi nista uhvatila.
    // Ovako se poredi sa verzijom koju je KLIJENT video.
    public void PostaviOcekivanuVerziju(Soba soba, byte[] rowVersion)
    {
        context.Entry(soba).Property(s => s.RowVersion).OriginalValue = rowVersion;
    }
}
