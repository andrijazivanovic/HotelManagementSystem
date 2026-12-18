namespace Hotel.Domen;

public class Soba
{
    public int Id { get; set; }
    public string BrojSobe { get; set; } = "";
    public int Sprat { get; set; }
    public decimal CenaPoNoci { get; set; }
    public StatusSobe Status { get; set; } = StatusSobe.Slobodna;

    public int TipSobeId { get; set; }
    public TipSobe? TipSobe { get; set; }

    // M:N sa Rezervacijom preko RezervacijaSoba
    public List<RezervacijaSoba> RezervacijeSoba { get; set; } = [];

    //null a ne prazan niz da EF ne pokusa da upise vrednost pri INSERT
    public byte[] RowVersion { get; set; } = null!;
}
