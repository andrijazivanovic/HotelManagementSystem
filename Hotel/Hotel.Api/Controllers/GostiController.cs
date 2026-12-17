using Hotel.Application.Gosti.Commands;
using Hotel.Application.Gosti.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers;

[Route("api/gosti")]
[ApiController]
[Authorize]
public class GostiController : ControllerBase
{
    private readonly ISender sender;

    public GostiController(ISender sender)
    {
        this.sender = sender;
    }

    // GET api/gosti?prezime=Mar
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] GetGostiQuery query)
    {
        return Ok(await sender.Send(query));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await sender.Send(new GetGostByIdQuery { Id = id }));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGostCommand command)
    {
        var id = await sender.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateGostCommand command)
    {
        command.Id = id;
        await sender.Send(command);
        return NoContent();
    }
}
