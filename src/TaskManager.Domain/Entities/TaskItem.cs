using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public TaskItemStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public User User { get; private set; } = null!;

    private TaskItem() { }

    public TaskItem(
        Guid userId,
        string title,
        string description)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty.", nameof(userId));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.", nameof(title));

        Id = Guid.NewGuid();
        UserId = userId;
        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Status = TaskItemStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string title, string description)
    {
        if (Status is TaskItemStatus.Completed or TaskItemStatus.Cancelled)
            throw new InvalidOperationException("Cannot update a completed or cancelled task.");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.", nameof(title));

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
    }

    public void Start()
    {
        if (Status != TaskItemStatus.Pending)
            throw new InvalidOperationException("Only pending tasks can be started.");

        Status = TaskItemStatus.InProgress;
    }

    public void Complete()
    {
        if (Status == TaskItemStatus.Cancelled)
            throw new InvalidOperationException("Cannot complete a cancelled task.");

        Status = TaskItemStatus.Completed;
    }

    public void Cancel()
    {
        if (Status == TaskItemStatus.Completed)
            throw new InvalidOperationException("Cannot cancel a completed task.");

        Status = TaskItemStatus.Cancelled;
    }
}