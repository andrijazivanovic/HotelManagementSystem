using Hotel.Domen;

namespace Hotel.Application.Repozitorijumi;

public interface ISobaRepository
{
    Task<List<Soba>> PretraziAsync(int? tipSobeId, StatusSobe? status, CancellationToken ct);
    Task<Soba?> VratiPoIdAsync(int id, CancellationToken ct);
    Task<List<Soba>> VratiPoIdjevimaAsync(IEnumerable<int> idjevi, CancellationToken ct);
    Task<bool> PostojiBrojAsync(string brojSobe, int? osimId, CancellationToken ct);
    Task<bool> ImaRezervacijeAsync(int id, CancellationToken ct);
    void Dodaj(Soba soba);
    void Obrisi(Soba soba);

    

    void PostaviOcekivanuVerziju(Soba soba, byte[] rowVersion);
}
