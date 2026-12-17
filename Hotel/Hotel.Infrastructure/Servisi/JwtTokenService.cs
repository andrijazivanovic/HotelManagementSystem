using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Hotel.Application.Auth;
using Hotel.Domen;
using Microsoft.IdentityModel.Tokens;

namespace Hotel.Infrastructure.Servisi;

public class JwtTokenService : IJwtService
{
    private readonly JwtPodesavanja jwt;

    public JwtTokenService(JwtPodesavanja jwt)
    {
        this.jwt = jwt;
    }

    public LoginOdgovorDto NapraviToken(Zaposleni korisnik, IList<string> uloge)
    {
        var claims = new List<Claim>
        {
            new("sub", korisnik.Id),
            new("name", korisnik.UserName!)
        };
        claims.AddRange(uloge.Select(u => new Claim("role", u)));

        var istice = DateTime.UtcNow.AddMinutes(jwt.TrajanjeMinuta);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Kljuc)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(claims: claims, expires: istice, signingCredentials: credentials);

        return new LoginOdgovorDto(new JwtSecurityTokenHandler().WriteToken(token), istice, uloge.ToList());
    }
}
