using Hotel.Application.Sobe.Commands;
using Hotel.Application.Sobe.Queries;
using Hotel.Domen;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers;

[Route("api/sobe")]
[ApiController]
[Authorize]
public class SobeController : ControllerBase
{
    private readonly ISender sender;

    public SobeController(ISender sender)
    {
        this.sender = sender;
    }

    // GET api/sobe?tipSobeId=2&status=Slobodna
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] GetSobeQuery query)
    {
        return Ok(await sender.Send(query));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await sender.Send(new GetSobaByIdQuery { Id = id }));
    }

    [HttpPost]
    [Authorize(Roles = Uloge.Menadzer)]
    public async Task<IActionResult> Create([FromBody] CreateSobaCommand command)
    {
        var id = await sender.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

   
    [HttpPut("{id:int}")]
    [Authorize(Roles = Uloge.Menadzer + "," + Uloge.Recepcioner)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSobaCommand command)
    {
        command.Id = id;
        await sender.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Uloge.Menadzer)]
    public async Task<IActionResult> Delete(int id)
    {
        await sender.Send(new DeleteSobaCommand { Id = id });
        return NoContent();
    }
}
