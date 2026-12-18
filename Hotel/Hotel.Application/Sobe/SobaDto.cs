using Hotel.Domen;

namespace Hotel.Application.Sobe;

public record SobaDto(
    int Id,
    string BrojSobe,
    int Sprat,
    decimal CenaPoNoci,
    StatusSobe Status,
    int TipSobeId,
    string TipSobe,
    byte[] RowVersion); // tema 8: klijent je vraca pri izmeni

public static class SobaMapiranje
{
    public static SobaDto UDto(this Soba s) =>
        new(s.Id, s.BrojSobe, s.Sprat, s.CenaPoNoci, s.Status, s.TipSobeId, s.TipSobe?.Naziv ?? "", s.RowVersion);
}
