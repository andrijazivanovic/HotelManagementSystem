using Hotel.Domen;

namespace Hotel.Application.TipoviSoba;

public record TipSobeDto(int Id, string Naziv, int Kapacitet);

public static class TipSobeMapiranje
{
    public static TipSobeDto UDto(this TipSobe t) => new(t.Id, t.Naziv, t.Kapacitet);
}
