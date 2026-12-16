using FluentValidation;
using Hotel.Domen;
using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.TipoviSoba.Commands;

public class CreateTipSobeCommand : IRequest<int>
{
    public string Naziv { get; set; } = "";
    public int Kapacitet { get; set; }
}

public class CreateTipSobeCommandValidator : AbstractValidator<CreateTipSobeCommand>
{
    public CreateTipSobeCommandValidator()
    {
        RuleFor(x => x.Naziv)
            .NotEmpty().WithMessage("Naziv tipa sobe je obavezan.")
            .MaximumLength(100).WithMessage("Naziv tipa sobe moze imati najvise 100 znakova.");
        RuleFor(x => x.Kapacitet)
            .InclusiveBetween(1, 10).WithMessage("Kapacitet mora biti izmedju 1 i 10.");
    }
}

public class CreateTipSobeCommandHandler : IRequestHandler<CreateTipSobeCommand, int>
{
    private readonly IUnitOfWork uow;

    public CreateTipSobeCommandHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<int> Handle(CreateTipSobeCommand request, CancellationToken cancellationToken)
    {
        if (await uow.TipoviSoba.PostojiNazivAsync(request.Naziv, null, cancellationToken))
        {
            throw new PoslovnoPraviloException($"Tip sobe '{request.Naziv}' vec postoji.");
        }

        var tip = new TipSobe { Naziv = request.Naziv, Kapacitet = request.Kapacitet };
        uow.TipoviSoba.Dodaj(tip);
        await uow.SacuvajAsync(cancellationToken);
        return tip.Id;
    }
}
