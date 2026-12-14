using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Hotel.Application.Auth;
using Hotel.Domen;
using Microsoft.IdentityModel.Tokens;

namespace Hotel.Infrastructure.Servisi;

public class JwtTokenService : IJwtService
{
    // isti kljuc se koristi i u Program.cs za proveru tokena
    public const string Kljuc = "ovojenekitajnikljuczahotelaplikaciju1234567890";
    private const int TrajanjeMinuta = 480;

    public LoginOdgovorDto NapraviToken(Zaposleni korisnik, IList<string> uloge)
    {
        var claims = new List<Claim>
        {
            new("sub", korisnik.Id),
            new("name", korisnik.UserName!)
        };
        claims.AddRange(uloge.Select(u => new Claim("role", u)));

        var istice = DateTime.UtcNow.AddMinutes(TrajanjeMinuta);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Kljuc)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(claims: claims, expires: istice, signingCredentials: credentials);

        return new LoginOdgovorDto(new JwtSecurityTokenHandler().WriteToken(token), istice, uloge.ToList());
    }
}