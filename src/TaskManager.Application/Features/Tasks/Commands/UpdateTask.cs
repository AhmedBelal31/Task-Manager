using MediatR;
using TaskManager.Application.Interfaces;

namespace TaskManager.Application.Features.Tasks.Commands;

public record UpdateTaskCommand(
    Guid TaskId,
    string Title,
    string Description) : IRequest;

public class UpdateTaskHandler : IRequestHandler<UpdateTaskCommand>
{
    private readonly ITaskRepository _taskRepository;

    public UpdateTaskHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task Handle(
        UpdateTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task is null)
            throw new KeyNotFoundException($"Task with id '{request.TaskId}' was not found.");

        task.Update(request.Title, request.Description);

        await _taskRepository.SaveChangesAsync(cancellationToken);
    }
}
