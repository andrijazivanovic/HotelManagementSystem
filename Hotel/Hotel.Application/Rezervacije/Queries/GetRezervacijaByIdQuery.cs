using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Rezervacije.Queries;

public class GetRezervacijaByIdQuery : IRequest<RezervacijaDto>
{
    public int Id { get; set; }
}

public class GetRezervacijaByIdQueryHandler : IRequestHandler<GetRezervacijaByIdQuery, RezervacijaDto>
{
    private readonly IUnitOfWork uow;

    public GetRezervacijaByIdQueryHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<RezervacijaDto> Handle(GetRezervacijaByIdQuery request, CancellationToken cancellationToken)
    {
        var rezervacija = await uow.Rezervacije.VratiPoIdAsync(request.Id, cancellationToken)
            ?? throw new NijePronadjenoException("Rezervacija", request.Id);
        return rezervacija.UDto();
    }
}
