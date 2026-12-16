using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.TipoviSoba.Queries;

public class GetTipSobeByIdQuery : IRequest<TipSobeDto>
{
    public int Id { get; set; }
}

public class GetTipSobeByIdQueryHandler : IRequestHandler<GetTipSobeByIdQuery, TipSobeDto>
{
    private readonly IUnitOfWork uow;

    public GetTipSobeByIdQueryHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<TipSobeDto> Handle(GetTipSobeByIdQuery request, CancellationToken cancellationToken)
    {
        var tip = await uow.TipoviSoba.VratiPoIdAsync(request.Id, cancellationToken)
            ?? throw new NijePronadjenoException("Tip sobe", request.Id);
        return tip.UDto();
    }
}
