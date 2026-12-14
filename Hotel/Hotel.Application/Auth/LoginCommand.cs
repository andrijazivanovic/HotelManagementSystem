using FluentValidation;
using Hotel.Domen;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Hotel.Application.Auth;

public class LoginCommand : IRequest<LoginOdgovorDto>
{
    public string KorisnickoIme { get; set; } = "";
    public string Lozinka { get; set; } = "";
}

public record LoginOdgovorDto(string Token, DateTime Istice, List<string> Uloge);

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.KorisnickoIme).NotEmpty().WithMessage("Korisnicko ime je obavezno.");
        RuleFor(x => x.Lozinka).NotEmpty().WithMessage("Lozinka je obavezna.");
    }
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginOdgovorDto>
{
    private readonly UserManager<Zaposleni> userManager;
    private readonly IJwtService jwtService;

    public LoginCommandHandler(UserManager<Zaposleni> userManager, IJwtService jwtService)
    {
        this.userManager = userManager;
        this.jwtService = jwtService;
    }

    public async Task<LoginOdgovorDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var korisnik = await userManager.FindByNameAsync(request.KorisnickoIme);
        if (korisnik == null || !await userManager.CheckPasswordAsync(korisnik, request.Lozinka))
        {
            throw new AuthException();
        }

        var uloge = await userManager.GetRolesAsync(korisnik);
        return jwtService.NapraviToken(korisnik, uloge);
    }
}
