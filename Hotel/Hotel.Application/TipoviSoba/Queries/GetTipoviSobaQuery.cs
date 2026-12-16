using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.TipoviSoba.Queries;

public class GetTipoviSobaQuery : IRequest<List<TipSobeDto>>
{
}

public class GetTipoviSobaQueryHandler : IRequestHandler<GetTipoviSobaQuery, List<TipSobeDto>>
{
    private readonly IUnitOfWork uow;

    public GetTipoviSobaQueryHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<List<TipSobeDto>> Handle(GetTipoviSobaQuery request, CancellationToken cancellationToken)
    {
        var tipovi = await uow.TipoviSoba.VratiSveAsync(cancellationToken);
        return tipovi.Select(t => t.UDto()).ToList();
    }
}
