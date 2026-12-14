namespace Hotel.Domen.Repozitorijumi;

// Unit of Work: svi repozitorijumi jednog zahteva dele isti kontekst,
// a izmene jedne komande se potvrdjuju zajedno jednim pozivom SacuvajAsync.
public interface IUnitOfWork
{
    ITipSobeRepository TipoviSoba { get; }
    ISobaRepository Sobe { get; }
    IGostRepository Gosti { get; }
    IRezervacijaRepository Rezervacije { get; }

    Task<int> SacuvajAsync(CancellationToken ct = default);
}
