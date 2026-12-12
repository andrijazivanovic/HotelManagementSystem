namespace Hotel.Domen;

// M:N veza Rezervacija <-> Soba sa dodatnim podatkom
public class RezervacijaSoba
{
    public int RezervacijaId { get; set; }
    public Rezervacija? Rezervacija { get; set; }

    public int SobaId { get; set; }
    public Soba? Soba { get; set; }

    // dodatni podatak: cena sobe u trenutku rezervacije
    // (ako menadzer kasnije promeni cenu sobe, postojece rezervacije se ne menjaju)
    public decimal CenaPoNoci { get; set; }
}
