using System.Text.Json.Serialization;
using FluentValidation;
using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Gosti.Commands;

public class UpdateGostCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Ime { get; set; } = "";
    public string Prezime { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Telefon { get; set; }
}

public class UpdateGostCommandValidator : AbstractValidator<UpdateGostCommand>
{
    public UpdateGostCommandValidator()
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

public class UpdateGostCommandHandler : IRequestHandler<UpdateGostCommand>
{
    private readonly IUnitOfWork uow;

    public UpdateGostCommandHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task Handle(UpdateGostCommand request, CancellationToken cancellationToken)
    {
        var gost = await uow.Gosti.VratiPoIdAsync(request.Id, cancellationToken)
            ?? throw new NijePronadjenoException("Gost", request.Id);

        if (await uow.Gosti.PostojiEmailAsync(request.Email, request.Id, cancellationToken))
        {
            throw new PoslovnoPraviloException($"Gost sa email adresom {request.Email} vec postoji.");
        }

        gost.Ime = request.Ime;
        gost.Prezime = request.Prezime;
        gost.Email = request.Email;
        gost.Telefon = request.Telefon;
        await uow.SacuvajAsync(cancellationToken);
    }
}
