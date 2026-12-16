using Hotel.Domen;

namespace Hotel.Application.Repozitorijumi;

public interface IGostRepository
{
    Task<List<Gost>> PretraziAsync(string? prezime, CancellationToken ct);
    Task<Gost?> VratiPoIdAsync(int id, CancellationToken ct);
    Task<bool> PostojiAsync(int id, CancellationToken ct);
    Task<bool> PostojiEmailAsync(string email, int? osimId, CancellationToken ct);
    void Dodaj(Gost gost);
}
