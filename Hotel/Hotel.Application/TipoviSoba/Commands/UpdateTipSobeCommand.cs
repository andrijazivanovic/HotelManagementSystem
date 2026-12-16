using System.Text.Json.Serialization;
using FluentValidation;
using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.TipoviSoba.Commands;

public class UpdateTipSobeCommand : IRequest
{
    [JsonIgnore] // dolazi iz rute, ne iz tela zahteva
    public int Id { get; set; }
    public string Naziv { get; set; } = "";
    public int Kapacitet { get; set; }
}

public class UpdateTipSobeCommandValidator : AbstractValidator<UpdateTipSobeCommand>
{
    public UpdateTipSobeCommandValidator()
    {
        RuleFor(x => x.Naziv)
            .NotEmpty().WithMessage("Naziv tipa sobe je obavezan.")
            .MaximumLength(100).WithMessage("Naziv tipa sobe moze imati najvise 100 znakova.");
        RuleFor(x => x.Kapacitet)
            .InclusiveBetween(1, 10).WithMessage("Kapacitet mora biti izmedju 1 i 10.");
    }
}

public class UpdateTipSobeCommandHandler : IRequestHandler<UpdateTipSobeCommand>
{
    private readonly IUnitOfWork uow;

    public UpdateTipSobeCommandHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task Handle(UpdateTipSobeCommand request, CancellationToken cancellationToken)
    {
        var tip = await uow.TipoviSoba.VratiPoIdAsync(request.Id, cancellationToken)
            ?? throw new NijePronadjenoException("Tip sobe", request.Id);

        if (await uow.TipoviSoba.PostojiNazivAsync(request.Naziv, request.Id, cancellationToken))
        {
            throw new PoslovnoPraviloException($"Tip sobe '{request.Naziv}' vec postoji.");
        }

        tip.Naziv = request.Naziv;
        tip.Kapacitet = request.Kapacitet;
        await uow.SacuvajAsync(cancellationToken);
    }
}
