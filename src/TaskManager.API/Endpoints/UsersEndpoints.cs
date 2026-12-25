using MediatR;
using TaskManager.Application.Features.Users.Commands;

namespace TaskManager.API.Endpoints;

public static class UsersEndpoints
{
    public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users").WithTags("Users");

        group.MapPost("/", async (CreateUserCommand command, ISender sender, CancellationToken ct) =>
        {
            var userId = await sender.Send(command, ct);
            return Results.Created($"/api/users/{userId}", new { Id = userId });
        });

        return app;
    }
}
