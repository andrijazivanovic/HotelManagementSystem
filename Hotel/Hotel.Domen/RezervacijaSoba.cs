namespace Hotel.Domen;

// M:N veza Rezervacija
public class RezervacijaSoba
{
    public int RezervacijaId { get; set; }
    public Rezervacija? Rezervacija { get; set; }

    public int SobaId { get; set; }
    public Soba? Soba { get; set; }

    // dodatni podatak cena sobe u trenutku rezervacije
    public decimal CenaPoNoci { get; set; }
}
