namespace Hotel.Application.Izuzeci;


public class KonkurentnaIzmenaException : Exception
{
    public KonkurentnaIzmenaException(Exception unutrasnji)
        : base("Podatak je u medjuvremenu izmenio drugi korisnik. Ucitajte najnoviju verziju i ponovite izmenu.", unutrasnji)
    {
    }
}
