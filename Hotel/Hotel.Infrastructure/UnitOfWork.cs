using Hotel.Application.Repozitorijumi;
using Hotel.Infrastructure.Repozitorijumi;

namespace Hotel.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly HotelContext context;

    public UnitOfWork(HotelContext context)
    {
        this.context = context;
        TipoviSoba = new TipSobeRepository(context);
        Sobe = new SobaRepository(context);
        Gosti = new GostRepository(context);
        Rezervacije = new RezervacijaRepository(context);
    }

    public ITipSobeRepository TipoviSoba { get; }
    public ISobaRepository Sobe { get; }
    public IGostRepository Gosti { get; }
    public IRezervacijaRepository Rezervacije { get; }

    public Task<int> SacuvajAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}
