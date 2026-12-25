using MediatR;
using TaskManager.Application.Interfaces;

namespace TaskManager.Application.Features.Tasks.Commands;

public record UpdateTaskCommand(
    Guid TaskId,
    string Title,
    string Description) : IRequest;

public class UpdateTaskHandler(ITaskRepository taskRepository) : IRequestHandler<UpdateTaskCommand>
{
    public async Task Handle(
        UpdateTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task is null)
            throw new KeyNotFoundException($"Task with id '{request.TaskId}' was not found.");

        task.Update(request.Title, request.Description);

        await taskRepository.SaveChangesAsync(cancellationToken);
    }
}
