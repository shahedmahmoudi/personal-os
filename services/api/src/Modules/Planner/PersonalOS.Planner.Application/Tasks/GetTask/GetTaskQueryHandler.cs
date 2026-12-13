using PersonalOS.Planner.Application.Abstractions.Persistence;
using PersonalOS.Planner.Application.Tasks.Models;

namespace PersonalOS.Planner.Application.Tasks.GetTask;

public sealed class GetTaskQueryHandler(
    IPlannerTaskRepository repository)
{
    public Task<PlannerTaskDto?> HandleAsync(
        GetTaskQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        return repository.GetByIdAsync(
            query.Id,
            cancellationToken);
    }
}