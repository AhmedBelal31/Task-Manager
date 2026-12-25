namespace TaskManager.Application.Features.Tasks.DTOs;

public record TaskResponse(
    Guid Id,
    string Title,
    string Description,
    string Status,
    DateTime CreatedAt);
