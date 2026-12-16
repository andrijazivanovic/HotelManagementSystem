namespace Hotel.Application.Izuzeci;

// -> 404 Not Found
public class NijePronadjenoException : Exception
{
    public NijePronadjenoException(string entitet, object kljuc)
        : base($"{entitet} sa identifikatorom {kljuc} ne postoji.")
    {
    }
}
