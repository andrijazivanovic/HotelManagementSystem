using System.Text.Json.Serialization;
using FluentValidation;
using Hotel.Domen;
using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Sobe.Commands;

// PUT /api/sobe/{id}

public class UpdateSobaCommand : IRequest
{
    [JsonIgnore] // dolazi iz rute
    public int Id { get; set; }
    public string BrojSobe { get; set; } = "";
    public int Sprat { get; set; }
    public decimal CenaPoNoci { get; set; }
    public StatusSobe Status { get; set; }
    public int TipSobeId { get; set; }

    // Tema 8: verzija sobe koju je klijent dobio u GET odgovoru
    public byte[] RowVersion { get; set; } = [];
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
        RuleFor(x => x.RowVersion)
            .NotEmpty().WithMessage("RowVersion je obavezan: posaljite verziju sobe koju ste dobili u GET odgovoru.");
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

        // Tema 8: EF ce u UPDATE dodati "AND RowVersion = <verzija klijenta>".
        // Ako je neko u medjuvremenu sacuvao sobu, UPDATE promeni 0 redova
        // -> DbUpdateConcurrencyException -> KonkurentnaIzmenaException -> 409 Conflict.
        uow.Sobe.PostaviOcekivanuVerziju(soba, request.RowVersion);

        soba.BrojSobe = request.BrojSobe;
        soba.Sprat = request.Sprat;
        soba.CenaPoNoci = request.CenaPoNoci;
        soba.Status = request.Status;
        soba.TipSobeId = request.TipSobeId;

        await uow.SacuvajAsync(cancellationToken);
    }
}
