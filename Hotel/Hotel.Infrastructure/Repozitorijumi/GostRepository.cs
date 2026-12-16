using Hotel.Domen;
using Hotel.Application.Repozitorijumi;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repozitorijumi;

public class GostRepository : IGostRepository
{
    private readonly HotelContext context;

    public GostRepository(HotelContext context)
    {
        this.context = context;
    }

    public Task<List<Gost>> PretraziAsync(string? prezime, CancellationToken ct)
    {
        var upit = context.Gosti.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(prezime))
        {
            upit = upit.Where(g => g.Prezime.Contains(prezime));
        }

        return upit.OrderBy(g => g.Prezime).ThenBy(g => g.Ime).ToListAsync(ct);
    }

    public Task<Gost?> VratiPoIdAsync(int id, CancellationToken ct) =>
        context.Gosti.FirstOrDefaultAsync(g => g.Id == id, ct);

    public Task<bool> PostojiAsync(int id, CancellationToken ct) =>
        context.Gosti.AnyAsync(g => g.Id == id, ct);

    public Task<bool> PostojiEmailAsync(string email, int? osimId, CancellationToken ct) =>
        context.Gosti.AnyAsync(g => g.Email == email && (osimId == null || g.Id != osimId), ct);

    public void Dodaj(Gost gost) => context.Gosti.Add(gost);
}
