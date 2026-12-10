using Hotel.Domen;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel.Domen;

public class Rezervacija
{
    public int Id { get; set; }
    public DateOnly DatumOd { get; set; }
    public DateOnly DatumDo { get; set; }
    public StatusRezervacije Status { get; set; } = StatusRezervacije.Kreirana;

    public int GostId { get; set; }
    public Gost? Gost { get; set; }

    public List<RezervacijaSoba> RezervacijeSoba { get; set; } = [];
}
