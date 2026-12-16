using Hotel.Domen;
using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Rezervacije.Commands;

public class OtkaziRezervacijuCommand : IRequest
{
    public int Id { get; set; }
}

public class OtkaziRezervacijuCommandHandler : IRequestHandler<OtkaziRezervacijuCommand>
{
    private readonly IUnitOfWork uow;

    public OtkaziRezervacijuCommandHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task Handle(OtkaziRezervacijuCommand request, CancellationToken cancellationToken)
    {
        var rezervacija = await uow.Rezervacije.VratiPoIdAsync(request.Id, cancellationToken)
            ?? throw new NijePronadjenoException("Rezervacija", request.Id);

        if (rezervacija.Status == StatusRezervacije.Otkazana)
        {
            throw new PoslovnoPraviloException("Rezervacija je vec otkazana.");
        }

        rezervacija.Status = StatusRezervacije.Otkazana;
        await uow.SacuvajAsync(cancellationToken);
    }
}
