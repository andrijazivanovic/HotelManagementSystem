namespace Hotel.Application.Izuzeci;

// -> 409 Conflict (zahtev je ispravan, ali se kosi sa stanjem sistema)
public class PoslovnoPraviloException : Exception
{
    public PoslovnoPraviloException(string poruka) : base(poruka)
    {
    }
}
