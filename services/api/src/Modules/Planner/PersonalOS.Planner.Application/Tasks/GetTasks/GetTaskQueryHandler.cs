using PersonalOS.Planner.Application.Abstractions.Persistence;
using PersonalOS.Planner.Application.Tasks.Models;

namespace PersonalOS.Planner.Application.Tasks.GetTasks;

public sealed class GetTasksQueryHandler(
    IPlannerTaskRepository repository)
{
    public Task<IReadOnlyList<PlannerTaskDto>> HandleAsync(
        GetTasksQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        ArgumentOutOfRangeException.ThrowIfLessThan(
            query.Page, 1);

        ArgumentOutOfRangeException.ThrowIfLessThan(
            query.PageSize, 1);

        ArgumentOutOfRangeException.ThrowIfGreaterThan(
            query.PageSize, 100);

        var offset = (query.Page - 1L) * query.PageSize;

        if (offset > int.MaxValue)
        {
            throw new ArgumentOutOfRangeException(
                nameof(query));
        }

        return repository.GetAllAsync(
            (int)offset,
            query.PageSize,
            cancellationToken);
    }
}