using Microsoft.AspNetCore.Mvc;

namespace JiraLike.API.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult CreateUser() 
    {
        throw new NotImplementedException();
    }
}
