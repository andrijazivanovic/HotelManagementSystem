using Hotel.Domen;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Sobe.Queries;

public class GetSobeQuery : IRequest<List<SobaDto>>
{
    public int? TipSobeId { get; set; }
    public StatusSobe? Status { get; set; }
}

public class GetSobeQueryHandler : IRequestHandler<GetSobeQuery, List<SobaDto>>
{
    private readonly IUnitOfWork uow;

    public GetSobeQueryHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<List<SobaDto>> Handle(GetSobeQuery request, CancellationToken cancellationToken)
    {
        var sobe = await uow.Sobe.PretraziAsync(request.TipSobeId, request.Status, cancellationToken);
        return sobe.Select(s => s.UDto()).ToList();
    }
}
