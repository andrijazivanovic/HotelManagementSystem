using Hotel.Domen;

namespace Hotel.Application.Auth;

// implementacija je u Infrastructure/Servisi/JwtTokenService
public interface IJwtService
{
    LoginOdgovorDto NapraviToken(Zaposleni korisnik, IList<string> uloge);
}
