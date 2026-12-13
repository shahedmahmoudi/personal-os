using PersonalOS.Planner.Domain.Tasks;

namespace PersonalOS.Planner.Application.Tasks.CreateTask;

public sealed record CreateTaskCommand(
    string Title,
    string? Description = null,
    PlannerTaskPriority Priority = PlannerTaskPriority.Normal,
    DateOnly? DueDate = null);