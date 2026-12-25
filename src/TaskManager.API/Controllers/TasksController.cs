using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManager.API.Common;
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
    public async Task<ActionResult<ApiResponse<object>>> Create(
        [FromBody] CreateTaskCommand command,
        CancellationToken ct)
    {
        var taskId = await sender.Send(command, ct);
        var response = ApiResponse<object>.Ok(new { Id = taskId }, "Task created successfully.");
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<TaskResponse>>>> GetByUser(
        Guid userId,
        CancellationToken ct)
    {
        var tasks = await sender.Send(new GetUserTasksQuery(userId), ct);
        return Ok(ApiResponse<IReadOnlyList<TaskResponse>>.Ok(tasks));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse>> Update(
        Guid id,
        [FromBody] UpdateTaskRequest request,
        CancellationToken ct)
    {
        await sender.Send(new UpdateTaskCommand(id, request.Title, request.Description), ct);
        return Ok(ApiResponse.Ok("Task updated successfully."));
    }

    [HttpPatch("{id:guid}/complete")]
    public async Task<ActionResult<ApiResponse>> Complete(
        Guid id,
        CancellationToken ct)
    {
        await sender.Send(new CompleteTaskCommand(id), ct);
        return Ok(ApiResponse.Ok("Task completed successfully."));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse>> Delete(
        Guid id,
        CancellationToken ct)
    {
        await sender.Send(new DeleteTaskCommand(id), ct);
        return Ok(ApiResponse.Ok("Task deleted successfully."));
    }
}
