namespace Hotel.Domen;

public class Rezervacija
{
    public int Id { get; set; }
    public DateOnly DatumOd { get; set; }
    public DateOnly DatumDo { get; set; }
    public StatusRezervacije Status { get; set; } = StatusRezervacije.Kreirana;

    public int GostId { get; set; }
    public Gost? Gost { get; set; }

    public string ZaposleniId { get; set; } = "";
    public Zaposleni? Zaposleni { get; set; }

    public List<RezervacijaSoba> RezervacijeSoba { get; set; } = [];

    public int BrojNoci => DatumDo.DayNumber - DatumOd.DayNumber;
}
