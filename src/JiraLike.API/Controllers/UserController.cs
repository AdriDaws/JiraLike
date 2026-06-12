using JiraLike.Application.Users.Commands;
using JiraLike.Application.Users.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace JiraLike.API.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
    {
        var user = await mediator.Send(command, cancellationToken);
        return Created($"/api/users/{user.Id}", user);
    }
}
