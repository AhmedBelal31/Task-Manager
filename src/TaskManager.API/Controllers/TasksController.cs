using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Features.Tasks.Commands;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Application.Features.Tasks.Queries;

namespace TaskManager.API.Controllers;

public record UpdateTaskRequest(string Title, string Description);

[ApiController]
[Route("api/[controller]")]
public class TasksController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateTaskCommand command,
        CancellationToken ct)
    {
        var taskId = await sender.Send(command, ct);
        return Created($"/api/tasks/{taskId}", new { Id = taskId });
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult<IReadOnlyList<TaskResponse>>> GetByUser(
        Guid userId,
        CancellationToken ct)
    {
        var tasks = await sender.Send(new GetUserTasksQuery(userId), ct);
        return Ok(tasks);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateTaskRequest request,
        CancellationToken ct)
    {
        await sender.Send(new UpdateTaskCommand(id, request.Title, request.Description), ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}/complete")]
    public async Task<IActionResult> Complete(
        Guid id,
        CancellationToken ct)
    {
        await sender.Send(new CompleteTaskCommand(id), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken ct)
    {
        await sender.Send(new DeleteTaskCommand(id), ct);
        return NoContent();
    }
}
