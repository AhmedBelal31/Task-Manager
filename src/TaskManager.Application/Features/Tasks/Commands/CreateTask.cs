using MediatR;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Features.Tasks.Commands;

public record CreateTaskCommand(
    Guid UserId,
    string Title,
    string Description) : IRequest<Guid>;

public class CreateTaskHandler(
    ITaskRepository taskRepository,
    IUserRepository userRepository) : IRequestHandler<CreateTaskCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateTaskCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            throw new KeyNotFoundException($"User with id '{request.UserId}' was not found.");

        var task = new TaskItem(request.UserId, request.Title, request.Description);

        await taskRepository.AddAsync(task, cancellationToken);
        await taskRepository.SaveChangesAsync(cancellationToken);

        return task.Id;
    }
}
