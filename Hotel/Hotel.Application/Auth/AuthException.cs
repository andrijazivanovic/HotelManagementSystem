namespace Hotel.Application.Auth;

// 401 Unauthorized
public class AuthException : Exception
{
    public AuthException() : base("Pogresno korisnicko ime ili lozinka.")
    {
    }
}
