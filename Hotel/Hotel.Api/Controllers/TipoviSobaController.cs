using Hotel.Application.TipoviSoba.Commands;
using Hotel.Application.TipoviSoba.Queries;
using Hotel.Domen;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers;

[Route("api/tipovi-soba")]
[ApiController]
[Authorize]
public class TipoviSobaController : ControllerBase
{
    private readonly ISender sender;

    public TipoviSobaController(ISender sender)
    {
        this.sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await sender.Send(new GetTipoviSobaQuery()));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await sender.Send(new GetTipSobeByIdQuery { Id = id }));
    }

    [HttpPost]
    [Authorize(Roles = Uloge.Menadzer)]
    public async Task<IActionResult> Create([FromBody] CreateTipSobeCommand command)
    {
        var id = await sender.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Uloge.Menadzer)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTipSobeCommand command)
    {
        command.Id = id;
        await sender.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Uloge.Menadzer)]
    public async Task<IActionResult> Delete(int id)
    {
        await sender.Send(new DeleteTipSobeCommand { Id = id });
        return NoContent();
    }
}
