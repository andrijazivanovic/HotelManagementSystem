namespace Hotel.Application.Auth;

// popunjava se iz appsettings.json (sekcija "Jwt")
public class JwtPodesavanja
{
    public string Kljuc { get; set; } = "";
    public int TrajanjeMinuta { get; set; } = 480;
}
