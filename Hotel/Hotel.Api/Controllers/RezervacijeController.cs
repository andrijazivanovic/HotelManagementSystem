using Hotel.Application.Rezervacije.Commands;
using Hotel.Application.Rezervacije.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers;

[Route("api/rezervacije")]
[ApiController]
[Authorize]
public class RezervacijeController : ControllerBase
{
    private readonly ISender sender;

    public RezervacijeController(ISender sender)
    {
        this.sender = sender;
    }

    // GET api/rezervacije?gostId=1
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] GetRezervacijeQuery query)
    {
        return Ok(await sender.Send(query));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await sender.Send(new GetRezervacijaByIdQuery { Id = id }));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRezervacijaCommand command)
    {
        command.ZaposleniId = User.FindFirst("sub")!.Value;
        var id = await sender.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPost("{id:int}/otkazi")]
    public async Task<IActionResult> Otkazi(int id)
    {
        await sender.Send(new OtkaziRezervacijuCommand { Id = id });
        return NoContent();
    }
}
