using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManager.API.Common;
using TaskManager.Application.Features.Users.Commands;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ApiResponse<object>>> Create(
        [FromBody] CreateUserCommand command,
        CancellationToken ct)
    {
        var userId = await sender.Send(command, ct);
        var response = ApiResponse<object>.Ok(new { Id = userId }, "User created successfully.");
        return StatusCode(StatusCodes.Status201Created, response);
    }
}
