namespace Hotel.Application.Izuzeci;

// -> 400 Bad Request (npr. zahtev pokazuje na tip sobe ili gosta koji ne postoji)
public class NeispravanZahtevException : Exception
{
    public NeispravanZahtevException(string poruka) : base(poruka)
    {
    }
}
