using Hotel.Domen;
using Hotel.Application.Repozitorijumi;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repozitorijumi;

public class TipSobeRepository : ITipSobeRepository
{
    private readonly HotelContext context;

    public TipSobeRepository(HotelContext context)
    {
        this.context = context;
    }

    public Task<List<TipSobe>> VratiSveAsync(CancellationToken ct) =>
        context.TipoviSoba.AsNoTracking().OrderBy(t => t.Naziv).ToListAsync(ct);

    public Task<TipSobe?> VratiPoIdAsync(int id, CancellationToken ct) =>
        context.TipoviSoba.FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<bool> PostojiAsync(int id, CancellationToken ct) =>
        context.TipoviSoba.AnyAsync(t => t.Id == id, ct);

    public Task<bool> PostojiNazivAsync(string naziv, int? osimId, CancellationToken ct) =>
        context.TipoviSoba.AnyAsync(t => t.Naziv == naziv && (osimId == null || t.Id != osimId), ct);

    public Task<bool> ImaSobeAsync(int id, CancellationToken ct) =>
        context.Sobe.AnyAsync(s => s.TipSobeId == id, ct);

    public void Dodaj(TipSobe tip) => context.TipoviSoba.Add(tip);

    public void Obrisi(TipSobe tip) => context.TipoviSoba.Remove(tip);
}
