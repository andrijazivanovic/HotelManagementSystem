using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Rezervacije.Queries;

public class GetRezervacijeQuery : IRequest<List<RezervacijaDto>>
{
    public int? GostId { get; set; }
}

public class GetRezervacijeQueryHandler : IRequestHandler<GetRezervacijeQuery, List<RezervacijaDto>>
{
    private readonly IUnitOfWork uow;

    public GetRezervacijeQueryHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<List<RezervacijaDto>> Handle(GetRezervacijeQuery request, CancellationToken cancellationToken)
    {
        var rezervacije = await uow.Rezervacije.PretraziAsync(request.GostId, cancellationToken);
        return rezervacije.Select(r => r.UDto()).ToList();
    }
}
