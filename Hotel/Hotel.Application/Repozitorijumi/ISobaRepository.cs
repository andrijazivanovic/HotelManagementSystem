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

    // Tema 8: verzija koju je klijent video kad je otvorio sobu
    void PostaviOcekivanuVerziju(Soba soba, byte[] rowVersion);
}
