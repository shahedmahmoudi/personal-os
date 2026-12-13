using PersonalOS.Planner.Domain.Tasks;

namespace PersonalOS.Planner.Application.Tasks.Models;

public sealed record PlannerTaskDto(
    Guid Id,
    string Title,
    string? Description,
    PlannerTaskStatus Status,
    PlannerTaskPriority Priority,
    DateOnly? DueDate,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    DateTimeOffset? CompletedAt);