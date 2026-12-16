using Hotel.Domen;

namespace Hotel.Application.Gosti;

public record GostDto(int Id, string Ime, string Prezime, string Email, string? Telefon);

public static class GostMapiranje
{
    public static GostDto UDto(this Gost g) => new(g.Id, g.Ime, g.Prezime, g.Email, g.Telefon);
}
