using Hotel.Domen;

namespace Hotel.Application.Repozitorijumi;

public interface ITipSobeRepository
{
    Task<List<TipSobe>> VratiSveAsync(CancellationToken ct);
    Task<TipSobe?> VratiPoIdAsync(int id, CancellationToken ct);
    Task<bool> PostojiAsync(int id, CancellationToken ct);
    Task<bool> PostojiNazivAsync(string naziv, int? osimId, CancellationToken ct);
    Task<bool> ImaSobeAsync(int id, CancellationToken ct);
    void Dodaj(TipSobe tip);
    void Obrisi(TipSobe tip);
}
