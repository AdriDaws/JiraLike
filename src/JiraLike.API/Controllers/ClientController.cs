using JiraLike.Application.Clients.Commands;
using JiraLike.Application.Clients.DTOs;
using JiraLike.Application.Clients.Queries;
using JiraLike.API.Requests.Clients;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace JiraLike.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ClientController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateClientCommand command, CancellationToken cancellationToken)
    {
        var client = await mediator.Send(command, cancellationToken);
        return Created($"/api/clients/{client.Id}", client);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var client = await mediator.Send(new GetClientByIdQuery(id), cancellationToken);
        return Ok(client);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClientDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var clients = await mediator.Send(new GetAllClientsQuery(), cancellationToken);
        return Ok(clients);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateClientRequest request, CancellationToken cancellationToken)
    {
        var client = await mediator.Send(new UpdateClientCommand(id, request.Name), cancellationToken);
        return Ok(client);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteClientByIdCommand(id), cancellationToken);
        return NoContent();
    }
}
