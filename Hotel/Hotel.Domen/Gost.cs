namespace Hotel.Domen;

public class Gost
{
    public int Id { get; set; }
    public string Ime { get; set; } = "";
    public string Prezime { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Telefon { get; set; }

    // 1:N - jedan gost ima vise rezervacija
    public List<Rezervacija> Rezervacije { get; set; } = [];
}
