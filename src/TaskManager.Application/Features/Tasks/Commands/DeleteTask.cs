using MediatR;
using TaskManager.Application.Interfaces;

namespace TaskManager.Application.Features.Tasks.Commands;

public record DeleteTaskCommand(Guid TaskId) : IRequest;

public class DeleteTaskHandler(ITaskRepository taskRepository) : IRequestHandler<DeleteTaskCommand>
{
    public async Task Handle(
        DeleteTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task is null)
            throw new KeyNotFoundException($"Task with id '{request.TaskId}' was not found.");

        taskRepository.Remove(task);
        await taskRepository.SaveChangesAsync(cancellationToken);
    }
}
