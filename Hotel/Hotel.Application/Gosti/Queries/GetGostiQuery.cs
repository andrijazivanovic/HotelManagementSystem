using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Gosti.Queries;

public class GetGostiQuery : IRequest<List<GostDto>>
{
    public string? Prezime { get; set; }
}

public class GetGostiQueryHandler : IRequestHandler<GetGostiQuery, List<GostDto>>
{
    private readonly IUnitOfWork uow;

    public GetGostiQueryHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<List<GostDto>> Handle(GetGostiQuery request, CancellationToken cancellationToken)
    {
        var gosti = await uow.Gosti.PretraziAsync(request.Prezime, cancellationToken);
        return gosti.Select(g => g.UDto()).ToList();
    }
}
