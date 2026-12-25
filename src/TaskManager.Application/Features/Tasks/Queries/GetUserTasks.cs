using MediatR;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Application.Interfaces;

namespace TaskManager.Application.Features.Tasks.Queries;

public record GetUserTasksQuery(Guid UserId) : IRequest<IReadOnlyList<TaskResponse>>;

public class GetUserTasksHandler
    : IRequestHandler<GetUserTasksQuery, IReadOnlyList<TaskResponse>>
{
    private readonly ITaskRepository _taskRepository;

    public GetUserTasksHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IReadOnlyList<TaskResponse>> Handle(
        GetUserTasksQuery request,
        CancellationToken cancellationToken)
    {
        var tasks = await _taskRepository.GetByUserIdAsync(request.UserId, cancellationToken);

        return tasks
            .Select(t => new TaskResponse(
                t.Id,
                t.Title,
                t.Description,
                t.Status.ToString(),
                t.CreatedAt))
            .ToList();
    }
}
