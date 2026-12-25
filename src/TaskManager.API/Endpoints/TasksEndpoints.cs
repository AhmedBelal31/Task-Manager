using MediatR;
using TaskManager.Application.Features.Tasks.Commands;
using TaskManager.Application.Features.Tasks.Queries;

namespace TaskManager.API.Endpoints;

public record UpdateTaskRequest(string Title, string Description);

public static class TasksEndpoints
{
    public static IEndpointRouteBuilder MapTasksEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks").WithTags("Tasks");

        group.MapPost("/", async (CreateTaskCommand command, ISender sender, CancellationToken ct) =>
        {
            var taskId = await sender.Send(command, ct);
            return Results.Created($"/api/tasks/{taskId}", new { Id = taskId });
        });

        group.MapGet("/user/{userId:guid}", async (Guid userId, ISender sender, CancellationToken ct) =>
        {
            var tasks = await sender.Send(new GetUserTasksQuery(userId), ct);
            return Results.Ok(tasks);
        });

        group.MapPut("/{id:guid}", async (Guid id, UpdateTaskRequest request, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new UpdateTaskCommand(id, request.Title, request.Description), ct);
            return Results.NoContent();
        });

        group.MapPatch("/{id:guid}/complete", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new CompleteTaskCommand(id), ct);
            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new DeleteTaskCommand(id), ct);
            return Results.NoContent();
        });

        return app;
    }
}
