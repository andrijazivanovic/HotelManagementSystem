using Hotel.Domen;
using System;
using System.Collections.Generic;
using System.Text;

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

    public List<RezervacijaSoba> RezervacijeSoba { get; set; } = [];

    // RowVersion se NE dodaje sada - tek posle merenja "pre" za temu 8
}
