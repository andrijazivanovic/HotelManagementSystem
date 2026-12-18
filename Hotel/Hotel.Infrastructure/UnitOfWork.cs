using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using Hotel.Infrastructure.Repozitorijumi;
using Microsoft.EntityFrameworkCore;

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

    public async Task<int> SacuvajAsync(CancellationToken ct = default)
    {
        try
        {
            return await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            // UPDATE ... WHERE Id = @id AND RowVersion = @verzija je promenio 0 redova:
            // neko je u medjuvremenu sacuvao noviju verziju. Prevodimo u izuzetak domena (-> 409).
            throw new KonkurentnaIzmenaException(ex);
        }
    }
}
