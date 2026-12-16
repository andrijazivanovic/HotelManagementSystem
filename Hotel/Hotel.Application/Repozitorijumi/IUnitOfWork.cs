using Hotel.Domen;

namespace Hotel.Application.Repozitorijumi;

// Unit of Work je da svi repozitorijumi jednog zahteva dijele isti kontekst

public interface IUnitOfWork
{
    ITipSobeRepository TipoviSoba { get; }
    ISobaRepository Sobe { get; }
    IGostRepository Gosti { get; }
    IRezervacijaRepository Rezervacije { get; }

    Task<int> SacuvajAsync(CancellationToken ct = default);
}
