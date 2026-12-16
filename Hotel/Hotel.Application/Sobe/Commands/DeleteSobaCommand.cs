using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Sobe.Commands;

public class DeleteSobaCommand : IRequest
{
    public int Id { get; set; }
}

public class DeleteSobaCommandHandler : IRequestHandler<DeleteSobaCommand>
{
    private readonly IUnitOfWork uow;

    public DeleteSobaCommandHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task Handle(DeleteSobaCommand request, CancellationToken cancellationToken)
    {
        var soba = await uow.Sobe.VratiPoIdAsync(request.Id, cancellationToken)
            ?? throw new NijePronadjenoException("Soba", request.Id);

        if (await uow.Sobe.ImaRezervacijeAsync(request.Id, cancellationToken))
        {
            throw new PoslovnoPraviloException("Soba ima rezervacije. Brisanje nije dozvoljeno, postavite status VanUpotrebe.");
        }

        uow.Sobe.Obrisi(soba);
        await uow.SacuvajAsync(cancellationToken);
    }
}
