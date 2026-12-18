using FluentValidation;
using Hotel.Domen;
using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;
using System.Text.Json.Serialization;

namespace Hotel.Application.Rezervacije.Commands;

public class CreateRezervacijaCommand : IRequest<int>
{
    public int GostId { get; set; }
    public DateOnly DatumOd { get; set; }
    public DateOnly DatumDo { get; set; }
    public List<int> SobaIds { get; set; } = [];

    [JsonIgnore]
    public string ZaposleniId { get; set; } = "";
}

public class CreateRezervacijaCommandValidator : AbstractValidator<CreateRezervacijaCommand>
{
    public CreateRezervacijaCommandValidator()
    {
        RuleFor(x => x.GostId).GreaterThan(0).WithMessage("Gost je obavezan.");
        RuleFor(x => x.DatumDo)
            .GreaterThan(x => x.DatumOd).WithMessage("Datum odlaska mora biti posle datuma dolaska.");
        RuleFor(x => x.SobaIds)
            .NotEmpty().WithMessage("Rezervacija mora imati bar jednu sobu.")
            .Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("Ista soba je navedena vise puta.");
    }
}

public class CreateRezervacijaCommandHandler : IRequestHandler<CreateRezervacijaCommand, int>
{
    private readonly IUnitOfWork uow;

    public CreateRezervacijaCommandHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<int> Handle(CreateRezervacijaCommand request, CancellationToken cancellationToken)
    {
        if (!await uow.Gosti.PostojiAsync(request.GostId, cancellationToken))
        {
            throw new NeispravanZahtevException($"Gost {request.GostId} ne postoji.");
        }

        var sobe = await uow.Sobe.VratiPoIdjevimaAsync(request.SobaIds, cancellationToken);
        var nepostojece = request.SobaIds.Except(sobe.Select(s => s.Id)).ToList();
        if (nepostojece.Count > 0)
        {
            throw new NeispravanZahtevException($"Sobe ne postoje: {string.Join(", ", nepostojece)}.");
        }

        var rezervacija = new Rezervacija
        {
            GostId = request.GostId,
            ZaposleniId = request.ZaposleniId,
            DatumOd = request.DatumOd,
            DatumDo = request.DatumDo,
            Status = StatusRezervacije.Kreirana
        };

        foreach (var soba in sobe)
        {
            if (soba.Status == StatusSobe.VanUpotrebe)
            {
                throw new PoslovnoPraviloException($"Soba {soba.BrojSobe} je van upotrebe.");
            }
            if (await uow.Rezervacije.SobaZauzetaAsync(soba.Id, request.DatumOd, request.DatumDo, cancellationToken))
            {
                throw new PoslovnoPraviloException($"Soba {soba.BrojSobe} je vec rezervisana u tom periodu.");
            }

            // M:N sa dodatnim podatkom: pamti se cena sobe u trenutku rezervacije
            rezervacija.RezervacijeSoba.Add(new RezervacijaSoba
            {
                SobaId = soba.Id,
                CenaPoNoci = soba.CenaPoNoci
            });
        }

        uow.Rezervacije.Dodaj(rezervacija);
        await uow.SacuvajAsync(cancellationToken);
        return rezervacija.Id;
    }
}
