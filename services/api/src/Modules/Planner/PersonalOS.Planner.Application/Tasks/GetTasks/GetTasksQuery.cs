namespace PersonalOS.Planner.Application.Tasks.GetTasks;

public sealed record GetTasksQuery(
    int Page = 1,
    int PageSize = 20);