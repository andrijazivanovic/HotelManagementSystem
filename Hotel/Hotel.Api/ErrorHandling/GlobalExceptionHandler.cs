using FluentValidation;
using Hotel.Application.Auth;
using Hotel.Application.Izuzeci;
using Microsoft.AspNetCore.Diagnostics;

namespace Hotel.Api.ErrorHandling;

// Jedno mesto gde se izuzeci iz aplikacionog sloja prevode u HTTP statusne kodove.
public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        IResult? odgovor = exception switch
        {
            ValidationException ve => Results.ValidationProblem(
                ve.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),

            NijePronadjenoException e => Results.Problem(
                title: "Nije pronadjeno", detail: e.Message, statusCode: StatusCodes.Status404NotFound),

            NeispravanZahtevException e => Results.Problem(
                title: "Neispravan zahtev", detail: e.Message, statusCode: StatusCodes.Status400BadRequest),

            PoslovnoPraviloException e => Results.Problem(
                title: "Krsenje poslovnog pravila", detail: e.Message, statusCode: StatusCodes.Status409Conflict),

            // Tema 8: neko je sacuvao noviju verziju podatka
            KonkurentnaIzmenaException e => Results.Problem(
                title: "Konflikt izmena", detail: e.Message, statusCode: StatusCodes.Status409Conflict),

            AuthException e => Results.Problem(
                title: "Prijava nije uspela", detail: e.Message, statusCode: StatusCodes.Status401Unauthorized),

            _ => null
        };

        if (odgovor == null)
        {
            return false; // nepoznata greska -> 500
        }

        await odgovor.ExecuteAsync(httpContext);
        return true;
    }
}
