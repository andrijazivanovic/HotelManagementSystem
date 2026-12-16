using Hotel.Domen;

namespace Hotel.Application.Repozitorijumi;

public interface IRezervacijaRepository
{
    Task<List<Rezervacija>> PretraziAsync(int? gostId, CancellationToken ct);
    Task<Rezervacija?> VratiPoIdAsync(int id, CancellationToken ct);

    // da li je soba vec zauzeta (neotkazanom rezervacijom) u periodu [datumOd, datumDo)
    Task<bool> SobaZauzetaAsync(int sobaId, DateOnly datumOd, DateOnly datumDo, CancellationToken ct);
    void Dodaj(Rezervacija rezervacija);
}
