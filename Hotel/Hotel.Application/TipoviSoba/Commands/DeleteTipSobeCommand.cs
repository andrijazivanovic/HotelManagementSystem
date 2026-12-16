using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.TipoviSoba.Commands;

public class DeleteTipSobeCommand : IRequest
{
    public int Id { get; set; }
}

public class DeleteTipSobeCommandHandler : IRequestHandler<DeleteTipSobeCommand>
{
    private readonly IUnitOfWork uow;

    public DeleteTipSobeCommandHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task Handle(DeleteTipSobeCommand request, CancellationToken cancellationToken)
    {
        var tip = await uow.TipoviSoba.VratiPoIdAsync(request.Id, cancellationToken)
            ?? throw new NijePronadjenoException("Tip sobe", request.Id);

        // strukturno pravilo: tip sobe se ne brise dok postoji makar jedna soba tog tipa
        if (await uow.TipoviSoba.ImaSobeAsync(request.Id, cancellationToken))
        {
            throw new PoslovnoPraviloException("Postoje sobe ovog tipa. Brisanje nije dozvoljeno.");
        }

        uow.TipoviSoba.Obrisi(tip);
        await uow.SacuvajAsync(cancellationToken);
    }
}
