using MediatR;
using TaskManager.Application.Interfaces;

namespace TaskManager.Application.Features.Tasks.Commands;

public record DeleteTaskCommand(Guid TaskId) : IRequest;

public class DeleteTaskHandler : IRequestHandler<DeleteTaskCommand>
{
    private readonly ITaskRepository _taskRepository;

    public DeleteTaskHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task Handle(
        DeleteTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task is null)
            throw new KeyNotFoundException($"Task with id '{request.TaskId}' was not found.");

        _taskRepository.Remove(task);
        await _taskRepository.SaveChangesAsync(cancellationToken);
    }
}
