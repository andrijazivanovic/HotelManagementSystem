using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Gosti.Queries;

public class GetGostByIdQuery : IRequest<GostDto>
{
    public int Id { get; set; }
}

public class GetGostByIdQueryHandler : IRequestHandler<GetGostByIdQuery, GostDto>
{
    private readonly IUnitOfWork uow;

    public GetGostByIdQueryHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<GostDto> Handle(GetGostByIdQuery request, CancellationToken cancellationToken)
    {
        var gost = await uow.Gosti.VratiPoIdAsync(request.Id, cancellationToken)
            ?? throw new NijePronadjenoException("Gost", request.Id);
        return gost.UDto();
    }
}
