using FluentValidation;
using Hotel.Domen;
using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Sobe.Commands;

public class CreateSobaCommand : IRequest<int>
{
    public string BrojSobe { get; set; } = "";
    public int Sprat { get; set; }
    public decimal CenaPoNoci { get; set; }
    public StatusSobe Status { get; set; } = StatusSobe.Slobodna;
    public int TipSobeId { get; set; }
}

public class CreateSobaCommandValidator : AbstractValidator<CreateSobaCommand>
{
    public CreateSobaCommandValidator()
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

public class CreateSobaCommandHandler : IRequestHandler<CreateSobaCommand, int>
{
    private readonly IUnitOfWork uow;

    public CreateSobaCommandHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<int> Handle(CreateSobaCommand request, CancellationToken cancellationToken)
    {
        if (!await uow.TipoviSoba.PostojiAsync(request.TipSobeId, cancellationToken))
        {
            throw new NeispravanZahtevException($"Tip sobe {request.TipSobeId} ne postoji. Nije moguce uneti sobu.");
        }
        if (await uow.Sobe.PostojiBrojAsync(request.BrojSobe, null, cancellationToken))
        {
            throw new PoslovnoPraviloException($"Soba sa brojem {request.BrojSobe} vec postoji.");
        }

        var soba = new Soba
        {
            BrojSobe = request.BrojSobe,
            Sprat = request.Sprat,
            CenaPoNoci = request.CenaPoNoci,
            Status = request.Status,
            TipSobeId = request.TipSobeId
        };

        uow.Sobe.Dodaj(soba);
        await uow.SacuvajAsync(cancellationToken);
        return soba.Id;
    }
}
