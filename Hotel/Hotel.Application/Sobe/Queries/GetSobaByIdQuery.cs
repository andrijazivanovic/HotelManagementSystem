using Hotel.Application.Izuzeci;
using Hotel.Application.Repozitorijumi;
using MediatR;

namespace Hotel.Application.Sobe.Queries;

public class GetSobaByIdQuery : IRequest<SobaDto>
{
    public int Id { get; set; }
}

public class GetSobaByIdQueryHandler : IRequestHandler<GetSobaByIdQuery, SobaDto>
{
    private readonly IUnitOfWork uow;

    public GetSobaByIdQueryHandler(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task<SobaDto> Handle(GetSobaByIdQuery request, CancellationToken cancellationToken)
    {
        var soba = await uow.Sobe.VratiPoIdAsync(request.Id, cancellationToken)
            ?? throw new NijePronadjenoException("Soba", request.Id);
        return soba.UDto();
    }
}
