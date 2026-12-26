using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Features.Users.Commands;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateUserCommand command,
        CancellationToken ct)
    {
        var userId = await sender.Send(command, ct);
        return Created($"/api/users/{userId}", new { Id = userId });
    }
}
