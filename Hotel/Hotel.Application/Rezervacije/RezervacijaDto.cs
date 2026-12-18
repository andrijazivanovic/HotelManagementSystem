using Hotel.Domen;

namespace Hotel.Application.Rezervacije;

public record RezervisanaSobaDto(int SobaId, string BrojSobe, decimal CenaPoNoci);

public record RezervacijaDto(
    int Id,
    int GostId,
    string Gost,
    string Kreirao,
    DateOnly DatumOd,
    DateOnly DatumDo,
    StatusRezervacije Status,
    int BrojNoci,
    decimal Ukupno,
    List<RezervisanaSobaDto> Sobe);

public static class RezervacijaMapiranje
{
    public static RezervacijaDto UDto(this Rezervacija r) =>
        new(
            r.Id,
            r.GostId,
            r.Gost == null ? "" : $"{r.Gost.Ime} {r.Gost.Prezime}",
            r.Zaposleni == null ? "" : $"{r.Zaposleni.Ime} {r.Zaposleni.Prezime}",
            r.DatumOd,
            r.DatumDo,
            r.Status,
            r.BrojNoci,
            r.RezervacijeSoba.Sum(rs => rs.CenaPoNoci) * r.BrojNoci,
            r.RezervacijeSoba
                .Select(rs => new RezervisanaSobaDto(rs.SobaId, rs.Soba?.BrojSobe ?? "", rs.CenaPoNoci))
                .ToList());
}
