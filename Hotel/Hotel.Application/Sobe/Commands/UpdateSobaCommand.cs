using System.Text.Json.Serialization;
using FluentValidation;
using Hotel.Domen;
using Hotel.Domen.Izuzeci;
using Hotel.Domen.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Sobe.Commands;

// PUT /api/sobe/{id} - ovde se radi tema 8.
// Klijent salje CELO stanje sobe kakvo je video kad je otvorio formu.
public class UpdateSobaCommand : IRequest
{
    [JsonIgnore] // dolazi iz rute
    public int Id { get; set; }
    public string BrojSobe { get; set; } = "";
    public int Sprat { get; set; }
    public decimal CenaPoNoci { get; set; }
    public StatusSobe Status { get; set; }
    public int TipSobeId { get; set; }
}

public class UpdateSobaCommandValidator : AbstractValidator<UpdateSobaCommand>
{
    public UpdateSobaCommandValidator()
    {
        RuleFor(x => x.BrojSobe)
            .NotEmpty().WithMessage("Broj sobe je obavezan.")
            .MaximumLength(10).WithMessage("Broj sobe moze imati najvise 10 znakova.");
        RuleFor(x => x.Sprat)
            .InclusiveBetween(0, 50).WithMessage("Sprat mora biti izmedju 0 i 50.");
        RuleFor(x => x.CenaPoNoci)
            .GreaterThan(0).WithMessage("Cena po noci mora biti pozitivan broj.")
            .LessThan(1_000_000).WithMessage("Cena po noci mora biti manja od 1 000 000.");
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status sobe nije ispravan (Slobodna, Ciscenje, VanUpotrebe).");
        RuleFor(x => x.TipSobeId)
            .GreaterThan(0).WithMessage("Tip sobe je obavezan.");
    }
}

public class UpdateSobaCommandHandler : IRequestHandler<UpdateSobaCommand>
{
    private readonly IUnitOfWork uow;

    public UpdateSobaCommandHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task Handle(UpdateSobaCommand request, CancellationToken cancellationToken)
    {
        var soba = await uow.Sobe.VratiPoIdAsync(request.Id, cancellationToken)
            ?? throw new NijePronadjenoException("Soba", request.Id);

        if (soba.TipSobeId != request.TipSobeId &&
            !await uow.TipoviSoba.PostojiAsync(request.TipSobeId, cancellationToken))
        {
            throw new NeispravanZahtevException($"Tip sobe {request.TipSobeId} ne postoji. Izmena sobe nije moguca.");
        }
        if (await uow.Sobe.PostojiBrojAsync(request.BrojSobe, request.Id, cancellationToken))
        {
            throw new PoslovnoPraviloException($"Soba sa brojem {request.BrojSobe} vec postoji.");
        }

        // Sva polja se prepisuju vrednostima iz zahteva.
        // Ako je klijent video staru verziju sobe, ovde ce tiho pregaziti tudju izmenu (lost update).
        soba.BrojSobe = request.BrojSobe;
        soba.Sprat = request.Sprat;
        soba.CenaPoNoci = request.CenaPoNoci;
        soba.Status = request.Status;
        soba.TipSobeId = request.TipSobeId;

        await uow.SacuvajAsync(cancellationToken);
    }
}
