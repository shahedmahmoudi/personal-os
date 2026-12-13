using PersonalOS.Planner.Domain.Tasks;

namespace PersonalOS.Planner.Application.Tasks.UpdateTask;

public sealed record UpdateTaskCommand(
    Guid Id,
    string Title,
    string? Description,
    PlannerTaskPriority Priority,
    DateOnly? DueDate);