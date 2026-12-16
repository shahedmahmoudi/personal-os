using PersonalOS.Planner.Domain.Exceptions;

namespace PersonalOS.Planner.Domain.Tasks;

public sealed class PlannerTask
{
    public Guid Id { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public PlannerTaskStatus Status { get; private set; }

    public PlannerTaskPriority Priority { get; private set; }

    public DateOnly? DueDate { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public DateTimeOffset? CompletedAt { get; private set; }
    public const int MaxTitleLength = 200;
    public const int MaxDescriptionLength = 4000;

    private PlannerTask() { }

    private static void ValidateDetails(
      string title,
      string? description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        if (title.Trim().Length > MaxTitleLength)
        {
            throw new ArgumentException(
                "Task title is too long.",
                nameof(title));
        }

        if (description?.Trim().Length > MaxDescriptionLength)
        {
            throw new ArgumentException(
                "Task description is too long.",
                nameof(description));
        }
    }

    public static PlannerTask Create(
        string title,
        string? description = null,
        PlannerTaskPriority priority = PlannerTaskPriority.Normal,
        DateOnly? dueDate = null
    )
    {
        ValidateDetails(title, description);

        if (!Enum.IsDefined(priority))
        {
            throw new ArgumentOutOfRangeException(nameof(priority));
        }

        return new PlannerTask
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim(),
            Status = PlannerTaskStatus.Pending,
            Priority = priority,
            DueDate = dueDate,
            CreatedAt = DateTimeOffset.UtcNow,
        };
    }

    public void Start()
    {
        EnsureStatus(PlannerTaskStatus.Pending);

        Status = PlannerTaskStatus.InProgress;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Complete()
    {
        EnsureStatus(PlannerTaskStatus.InProgress);

        var now = DateTimeOffset.UtcNow;

        Status = PlannerTaskStatus.Completed;
        CompletedAt = now;
        UpdatedAt = now;
    }

    public void Cancel()
    {
        if (Status is not (PlannerTaskStatus.Pending or PlannerTaskStatus.InProgress))
        {
            throw new PlannerTaskStateException("Only active tasks can be cancelled.");
        }

        Status = PlannerTaskStatus.Cancelled;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Update(
        string title,
        string? description,
        PlannerTaskPriority priority,
        DateOnly? dueDate
    )
    {
        if (Status is PlannerTaskStatus.Completed or PlannerTaskStatus.Cancelled)
        {
            throw new PlannerTaskStateException("Only active tasks can be updated.");
        }

        ValidateDetails(title, description);

        if (!Enum.IsDefined(priority))
        {
            throw new ArgumentOutOfRangeException(nameof(priority));
        }

        Title = title.Trim();
        Description = description?.Trim();
        Priority = priority;
        DueDate = dueDate;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private void EnsureStatus(PlannerTaskStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new PlannerTaskStateException($"Task must have status {expectedStatus}.");
        }
    }
}
