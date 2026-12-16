using FluentValidation;
using Hotel.Domen;
using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Gosti.Commands;

public class CreateGostCommand : IRequest<int>
{
    public string Ime { get; set; } = "";
    public string Prezime { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Telefon { get; set; }
}

public class CreateGostCommandValidator : AbstractValidator<CreateGostCommand>
{
    public CreateGostCommandValidator()
    {
        RuleFor(x => x.Ime).NotEmpty().MaximumLength(50).WithMessage("Ime je obavezno (najvise 50 znakova).");
        RuleFor(x => x.Prezime).NotEmpty().MaximumLength(50).WithMessage("Prezime je obavezno (najvise 50 znakova).");
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email je obavezan.")
            .EmailAddress().WithMessage("Email nije ispravan.")
            .MaximumLength(100);
        RuleFor(x => x.Telefon).MaximumLength(30);
    }
}

public class CreateGostCommandHandler : IRequestHandler<CreateGostCommand, int>
{
    private readonly IUnitOfWork uow;

    public CreateGostCommandHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<int> Handle(CreateGostCommand request, CancellationToken cancellationToken)
    {
        if (await uow.Gosti.PostojiEmailAsync(request.Email, null, cancellationToken))
        {
            throw new PoslovnoPraviloException($"Gost sa email adresom {request.Email} vec postoji.");
        }

        var gost = new Gost
        {
            Ime = request.Ime,
            Prezime = request.Prezime,
            Email = request.Email,
            Telefon = request.Telefon
        };

        uow.Gosti.Dodaj(gost);
        await uow.SacuvajAsync(cancellationToken);
        return gost.Id;
    }
}
