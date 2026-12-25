using MediatR;
using TaskManager.Application.Interfaces;

namespace TaskManager.Application.Features.Tasks.Commands;

public record CompleteTaskCommand(Guid TaskId) : IRequest;

public class CompleteTaskHandler(ITaskRepository taskRepository) : IRequestHandler<CompleteTaskCommand>
{
    public async Task Handle(
        CompleteTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task is null)
            throw new KeyNotFoundException($"Task with id '{request.TaskId}' was not found.");

        task.Complete();

        await taskRepository.SaveChangesAsync(cancellationToken);
    }
}
